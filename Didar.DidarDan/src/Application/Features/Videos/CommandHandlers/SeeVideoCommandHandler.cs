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
        const string accUserBizDomainsql =
            "select Id from accUserBizDomain where BizDomainId=@TenantId and UserId=@UserId";
        const string sql =
            "INSERT INTO [DidarDan].[accUserBizDomainVideo] (VideoId, accUserBizDomainId) VALUES (@VideoId, @accUserBizDomainId)";
        var accUserBizDomainId = await _connection.QueryFirstAsync<AccUserBizDomainDbDto>(accUserBizDomainsql, request);
        var rowsAffected = await _connection.ExecuteAsync(sql,
            new SeeVideoParamDbDto(request.VideoId,accUserBizDomainId.Id));
        await _connection.CloseAsync();
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert");
    }
}