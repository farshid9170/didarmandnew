using System.Data;
using Application.Features.Videos.DTO;
using Application.Features.Videos.Queries;
using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Features.Videos.QueryHandlers;

public class UserHelpSliderQueryHandler : IRequestHandler<UserHelpSliderQuery, UserHelpSliderDto>
{
    private readonly SqlConnection _connection;

    public UserHelpSliderQueryHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<UserHelpSliderDto> Handle(UserHelpSliderQuery request,
        CancellationToken cancellationToken)
    {
        const string seeSql =
            "select videos.Id ,videos.URL,videos.Rate,videos.Thumbnail,videos.IsPinned,accDomainVideo.accUserBizDomainId, PRMUser.CommonUserId UserId,videos.Title , videos.Description  from [DidarMand].[Videos] videos left join [DidarMand].[accUserBizDomainVideo] accDomainVideo on videos.Id = accDomainVideo.VideoId left join accUserBizDomain on accDomainVideo.accUserBizDomainId=accUserBizDomain.Id left join PRMUser on accUserBizDomain.UserId = PRMUser.CommonUserId ";
      
        
        const string getUserGlobalRateSql =
            "WITH UserRates AS (SELECT accUserBizDomain.UserId, RANK() OVER (ORDER BY SUM(videos.Rate) DESC) AS Rank FROM [DidarMand].[Videos] videos JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id GROUP BY accUserBizDomain.UserId) SELECT Rank FROM UserRates WHERE UserId=@UserId;";
        const string getUserNotFoundGlobalRateSql =
            "WITH UserRates AS (SELECT accUserBizDomain.UserId, RANK() OVER (ORDER BY SUM(videos.Rate) DESC) AS Rank FROM [DidarMand].[Videos] videos JOIN [DidarMand].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id GROUP BY accUserBizDomain.UserId) SELECT Rank FROM UserRates ;";
        var sql = string.Concat(getUserGlobalRateSql,seeSql);
        await using var multi = await _connection.QueryMultipleAsync(sql, request);
        var getUserGlobalRate = (await multi.ReadFirstOrDefaultAsync<GetUserRateDbDto>());


        var countSee = await multi.ReadAsync<VideoResponseDbDto>();
        var totalCount = countSee.GroupBy(x => x.Id).Count();
        var userCount = countSee.Count(x => x.UserId == request.UserId);

        if (getUserGlobalRate is null )
        {
            getUserGlobalRate = new GetUserRateDbDto(0);
            await using var multiNotFound = await _connection.QueryMultipleAsync(getUserNotFoundGlobalRateSql, request);
            getUserGlobalRate.Rank =  ((await multiNotFound.ReadAsync<GetUserRateDbDto>()).ToList().Count())+1;
        }
        await _connection.CloseAsync();
        return new UserHelpSliderDto(getUserGlobalRate.Rank, totalCount - userCount);
    }
}