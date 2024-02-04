using Application.Features.Videos.Commands;
using Application.Features.Videos.DTO;
using Dapper;
using Didar.Common.WebFramework;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Application.Features.Videos.CommandHandlers;

public class SeeVideoCommandHandler : IRequestHandler<SeeVideoCommand>
{
    private readonly SqlConnection _connection;

    public SeeVideoCommandHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task Handle(SeeVideoCommand request, CancellationToken cancellationToken)
    {
        const string getIdAccUserBizDomainSql =
            "select Id from accUserBizDomain where UserId=@UserId";
        const string accUserBizDomainsql =
            "select Id from accUserBizDomain where BizDomainId=@TenantId and UserId=@UserId";
        const string sql =
            "INSERT INTO [DidarMand].[accUserBizDomainVideo] (VideoId, accUserBizDomainId,CreateDateTime) VALUES (@VideoId, @accUserBizDomainId,@CreateDateTime)";
        var accUserBizDomainId = await _connection.QueryFirstAsync<AccUserBizDomainDbDto>(accUserBizDomainsql, request);
        const string checkUserSeenVideo =
            "select * from [DidarMand].[accUserBizDomainVideo] where VideoId=@VideoId and accUserBizDomainId IN  @accUserBizDomainIds ";
        var getIdAccUserBizDomain = await _connection.QueryAsync<Guid>(getIdAccUserBizDomainSql,
            request);
        
        
        var rowsSeenVideo = await _connection.QueryFirstOrDefaultAsync(checkUserSeenVideo,
            new SeeVideoParamInTenantDbDto(request.VideoId,  getIdAccUserBizDomain));
        if (rowsSeenVideo != null)
            return;
        var rowsAffected = await _connection.ExecuteAsync(sql,
            new SeeVideoParamDbDto(request.VideoId, accUserBizDomainId.Id,DateTime.Now));
        await _connection.CloseAsync();
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert");
    }
}