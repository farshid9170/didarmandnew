using System.Data;
using Application.Features.Videos.DTO;
using Application.Features.Videos.Queries;
using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Application.Features.Videos.QueryHandlers;

public class VideoQueryHandler : IRequestHandler<VideoQuery, IReadOnlyList<GetAllVideoWithShowDto>>
{	
    private readonly SqlConnection _connection;
    public VideoQueryHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<IReadOnlyList<GetAllVideoWithShowDto>> Handle(VideoQuery request,
        CancellationToken cancellationToken)
    {
        const string sql =
            "select videos.Id ,videos.URL,videos.Rate,videos.Thumbnail,accDomainVideo.accUserBizDomainId, PRMUser.CommonUserId UserId,videos.Title," +
            "videos.Description  from [DidarMand].[Videos] videos left join [DidarMand].[accUserBizDomainVideo] accDomainVideo on videos.Id = accDomainVideo.VideoId left join accUserBizDomain on accDomainVideo.accUserBizDomainId=accUserBizDomain.Id left join PRMUser on accUserBizDomain.UserId = PRMUser.CommonUserId";
        var result = await _connection.QueryAsync<VideoResponseDbDto>(sql, request);
        return result.Where(q=>q.UserId==request.UserId || q.UserId is null).Select(q => new GetAllVideoWithShowDto(q.Id,
            q.URL, q.Rate, q.Thumbnail, q.accUserBizDomainId is object && q.UserId == request.UserId,q.Title ?? "",q.Description?? "")).ToList();
    }
}