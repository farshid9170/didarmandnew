using Application.Features.Videos.DTO;
using Application.Features.Videos.Queries;
using Dapper;
using MediatR;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Application.Features.Videos.QueryHandlers;

public class UserDetailQueryHandler : IRequestHandler<UserDetailQuery, GetUserDetailDto>
{
    private readonly SqlConnection _connection;

    public UserDetailQueryHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<GetUserDetailDto> Handle(UserDetailQuery request,
        CancellationToken cancellationToken)
    {
        const string getUserDetailAndRateSql =
            @"SELECT CONCAT(PRMUser.FirstName, ' ', PRMUser.LastName) AS FullName,
       COALESCE(SUM(videos.Rate * COALESCE(didarDan.RecentScore, 1)), 0) AS TotalRate,
       PRMUser.PictureFileName
FROM   PRMUser
       LEFT JOIN accUserBizDomain
         ON PRMUser.CommonUserId = accUserBizDomain.UserId
       LEFT JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo
         ON accUserBizDomain.Id = accDomainVideo.accUserBizDomainId
       LEFT JOIN [DidarMand].[Videos] videos
         ON videos.Id = accDomainVideo.VideoId
       LEFT JOIN (SELECT accUserBizDomainId,
                         MAX(RecentScore) AS RecentScore
                  FROM   DidarDan.AccUserBizDomainVideos
                  GROUP  BY AccUserBizDomainVideos.accUserBizDomainId) AS didarDan
         ON didarDan.AccUserBizDomainId = accUserBizDomain.Id
WHERE  PRMUser.CommonUserId = @UserId
GROUP  BY CONCAT(PRMUser.FirstName, ' ', PRMUser.LastName),
          PRMUser.PictureFileName;";

        const string getUserNotFoundDetailAndRateSql =
            "SELECT CONCAT(PRMUser.FirstName, ' ', PRMUser.LastName) AS FullName,TotalRate =0,PictureFileName FROM  PRMUser  WHERE PRMUser.CommonUserId= @UserId;";

        const string baseGetUserTenantRateSql =
            @"SELECT CONCAT(PRMUser.FirstName, ' ', PRMUser.LastName) AS FullName,
       COALESCE(Sum(videos.Rate * COALESCE(didarDan.RecentScore, 1)), 0) AS UserRate,
       PRMUser.PictureFileName                          AS PictureFileName,
       PRMUser.CommonUserId                             as UserId,
       accUserBizDomain.BizDomainId
FROM   [DidarMand].[Videos] videos
       RIGHT JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo
               ON videos.Id = accDomainVideo.VideoId
       RIGHT JOIN accUserBizDomain
               ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id
       RIGHT JOIN PRMUser
               ON accUserBizDomain.UserId = PRMUser.CommonUserId
       LEFT JOIN (select accUserBizDomainId,
                         Max(RecentScore) RecentScore
                  from   DidarDan.AccUserBizDomainVideos
                  group  by AccUserBizDomainVideos.accUserBizDomainId) as
                 didarDan
              on didarDan.AccUserBizDomainId = UserId
WHERE  IsDisabled = 0
GROUP  BY CONCAT(PRMUser.FirstName, ' ', PRMUser.LastName),
          PRMUser.PictureFileName,
          PRMUser.CommonUserId,
          accUserBizDomain.BizDomainId
ORDER  BY UserRate DESC;";

        const string getUserGlobalRateSql =
            @"WITH UserRates
     AS (SELECT accUserBizDomain.UserId,
                Dense_Rank()
                  OVER (
                    ORDER BY COALESCE(Sum(videos.Rate * COALESCE(didarDan.RecentScore, 1
                  )), 0
                  )
                  DESC ) AS
                Rank
         FROM   [DidarMand].[Videos] videos
                JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo
                  ON videos.Id = accDomainVideo.VideoId
                JOIN accUserBizDomain
                  ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id
                LEFT JOIN (select accUserBizDomainId,
                                  Max(RecentScore) RecentScore
                           from   DidarDan.AccUserBizDomainVideos
                           group  by AccUserBizDomainVideos.accUserBizDomainId)
                          as
                          didarDan
                       on didarDan.AccUserBizDomainId = UserId
         GROUP  BY accUserBizDomain.UserId)
SELECT Rank
FROM   UserRates
WHERE  UserId = @UserId;";

        const string getUserNotFoundGlobalRateSql =
            @"WITH UserRates
     AS (SELECT accUserBizDomain.UserId,
                Dense_Rank()
                  OVER (
                    ORDER BY COALESCE(Sum(videos.Rate * COALESCE(didarDan.RecentScore, 1
                  )), 0
                  )
                  DESC ) AS Rank
         FROM   [DidarMand].[Videos] videos
                JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo
                  ON videos.Id = accDomainVideo.VideoId
                JOIN accUserBizDomain
                  ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id
				LEFT JOIN (select accUserBizDomainId,
                                  Max(RecentScore) RecentScore
                           from   DidarDan.AccUserBizDomainVideos
                           group  by AccUserBizDomainVideos.accUserBizDomainId)
                          as
                          didarDan
                       on didarDan.AccUserBizDomainId = UserId
         GROUP  BY accUserBizDomain.UserId)
SELECT Rank
FROM   UserRates;";

        var sql = string.Concat(getUserDetailAndRateSql, baseGetUserTenantRateSql, getUserGlobalRateSql);
        var sqlNotFound = string.Concat(getUserNotFoundDetailAndRateSql,
            getUserNotFoundGlobalRateSql);
        await using var multi = await _connection.QueryMultipleAsync(sql, request);
        var getUserDetailAndRate = (await multi.ReadFirstOrDefaultAsync<UserDbDto>());

        var zeroRate = 0;
        if (getUserDetailAndRate == null || getUserDetailAndRate.TotalRate == zeroRate)
        {
            await _connection.CloseAsync();
            return new GetUserDetailDto(getUserDetailAndRate?.FullName ?? "", zeroRate,
            getUserDetailAndRate?.PictureFileName ?? "", zeroRate, zeroRate);
        }

        else
        {
            var getUserTenantRate = 0;
            var getUserTenantRatedb = (await multi.ReadAsync<UserWithUserIdDbDto>());
            foreach (var item in getUserTenantRatedb.Where(q => q.BizDomainId == request.TenantId))
                item.UserRate = getUserTenantRatedb.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate);

            var groupedItem = getUserTenantRatedb.Where(q => q.BizDomainId == request.TenantId)
                .GroupBy(q => q.UserRate).OrderByDescending(q => q.Key);
            var countUserTop = 0;
            foreach (var item in groupedItem.Select((value, i) => new { i, value }))
            {
                foreach (var item2 in item.value)
                {
                    if (item.value.All(q => q.UserId != request.UserId))
                        countUserTop++;
                    if (item2.UserId == request.UserId)
                    {
                        getUserTenantRate = countUserTop + 1;
                        break;
                    }
                }
            }

            var getUserGlobalRate = (await multi.ReadFirstOrDefaultAsync<GetUserRateDbDto>());

            await _connection.CloseAsync();
            return new GetUserDetailDto(getUserDetailAndRate?.FullName ?? "", getUserDetailAndRate!.TotalRate,
                getUserDetailAndRate?.PictureFileName ?? "", getUserTenantRate, getUserGlobalRate!.Rank);
        }
    }
}