using System.Data;
using Dapper;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.CleanArchitecture.Application.Features.Videos.Queries;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.QueryHandlers;

public class GetVideoQueryHandler : IRequestHandler<VideoQuery, IReadOnlyList<GetAllVideoWithShowDto>>
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public GetVideoQueryHandler(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("Didar");
    }

    public async Task<IReadOnlyList<GetAllVideoWithShowDto>> Handle(VideoQuery request,
        CancellationToken cancellationToken)
    {
        const string sql =
            "select videos.Id ,videos.URL,videos.Rate,videos.Thumbnail,accDomainVideo.accUserBizDomainId  from [DidarDan].[Videos] videos left join [DidarDan].[accUserBizDomainVideo] accDomainVideo on videos.Id = accDomainVideo.VideoId left join accUserBizDomain on accDomainVideo.accUserBizDomainId=accUserBizDomain.Id left join PRMUser on accUserBizDomain.UserId = PRMUser.CommonUserId where accUserBizDomain.UserId=@UserId or accUserBizDomain.UserId is null";
        using var connection = CreateConnection();
        var result = await connection.QueryAsync<VideoResponseDbDto>(sql, request);
        return result.Select(q => new GetAllVideoWithShowDto(q.Id,
            q.URL, q.Rate, q.Thumbnail, q.accUserBizDomainId is object)).ToList();
    }
}