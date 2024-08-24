using Application.Features.Videos.DTO;
using Application.Features.Videos.Queries;
using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Application.Features.Videos.QueryHandlers;

public class
    UserRatesByTenantQueryHandler : IRequestHandler<UserRateByTenantQuery, IReadOnlyList<GetUserRateByTenantDto>>
{
    private readonly SqlConnection _connection;

    public UserRatesByTenantQueryHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<IReadOnlyList<GetUserRateByTenantDto>> Handle(UserRateByTenantQuery request,
        CancellationToken cancellationToken)
    {
        const string getUserAndRate =
            @"SELECT CONCAT(PRMUser.FirstName, ' ', PRMUser.LastName) AS FullName,
       COALESCE(SUM(videos.Rate), 0)                    AS UserRate,
       PRMUser.PictureFileName                          AS PictureFileName,
       PRMUser.CommonUserId                             as UserId,
       accUserBizDomain.BizDomainId 
FROM [DidarMand].[Videos] videos
         RIGHT JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId
         RIGHT JOIN
     accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id
         RIGHT JOIN PRMUser ON accUserBizDomain.UserId =
                               PRMUser.CommonUserId
WHERE
    IsDisabled = 0
GROUP BY CONCAT(PRMUser.FirstName, ' ', PRMUser.LastName), PRMUser.PictureFileName, PRMUser.CommonUserId , accUserBizDomain.BizDomainId
ORDER BY UserRate DESC;";
        var getRanksql =
            @"WITH UserRates as  (SELECT accUserBizDomain.UserId, RANK() OVER (ORDER BY SUM(videos.Rate) DESC)
AS Rank FROM [DidarMand].[Videos] videos JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo
ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId
= accUserBizDomain.Id WHERE accUserBizDomain.BizDomainId = @TenantId
and accUserBizDomain.IsDisabled = 0
GROUP BY accUserBizDomain.UserId)
SELECT Rank,UserId FROM UserRates";
        var sql = string.Concat(getUserAndRate, getRanksql);
        await using var multi = await _connection.QueryMultipleAsync(sql, request);
        var getUserDetailAndRate = (await multi.ReadAsync<UserWithUserIdDbDto>()).ToList();
        var getUserTenantRate = (await multi.ReadAsync<GetUserRateByTenantDbDto>());
        var result = (from item in getUserDetailAndRate.Where(q => q.BizDomainId == request.TenantId)
                      let userRate = getUserDetailAndRate.Where(q => q.UserId == item.UserId).Sum(q => q.UserRate)
                      let rank =
                      (getUserTenantRate.FirstOrDefault(q => q.UserId == item.UserId))?.Rank ?? int.MaxValue
                      select new GetUserRateByTenantWithRankDto(item.FullName, userRate, item.PictureFileName, rank, item.UserId, item.BizDomainId)).ToList();
        await _connection.CloseAsync();
        return result.OrderByDescending(q => q.UserRate).Select(q => new GetUserRateByTenantDto(q.FullName, q.UserRate, q.PictureFileName, q.UserId, q.BizDomainId)).ToList();
    }
}