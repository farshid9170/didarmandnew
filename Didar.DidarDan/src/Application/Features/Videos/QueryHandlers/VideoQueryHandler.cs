using System.Collections.Immutable;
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
            "select videos.Id ,videos.URL,videos.Rate,videos.Thumbnail,videos.IsPinned,accDomainVideo.accUserBizDomainId, PRMUser.CommonUserId UserId,videos.Title," +
            "videos.Description  from [DidarMand].[Videos] videos left join [DidarMand].[accUserBizDomainVideo] accDomainVideo on videos.Id = accDomainVideo.VideoId left join accUserBizDomain on accDomainVideo.accUserBizDomainId=accUserBizDomain.Id left join PRMUser on accUserBizDomain.UserId = PRMUser.CommonUserId";
        var data = await _connection.QueryAsync<VideoResponseDbDto>(sql, request);
        var grouped = data.GroupBy(x => x.Id).ToList();
        var result = new List<GetAllVideoWithShowDto>();
        foreach (var item in grouped)
        {
            foreach (var videoResponseDbDto in item)
            {
                if (result.All(m => m.Id != videoResponseDbDto.Id))
                    result.Add(new GetAllVideoWithShowDto(videoResponseDbDto.Id, videoResponseDbDto.URL, videoResponseDbDto.Rate, videoResponseDbDto.Thumbnail, item.Any(m => m.UserId == request.UserId), videoResponseDbDto.Title, videoResponseDbDto.Description,videoResponseDbDto.IsPinned));
            }

        }
        return result.OrderByDescending(q=>q.Id).ToList();
    }
}