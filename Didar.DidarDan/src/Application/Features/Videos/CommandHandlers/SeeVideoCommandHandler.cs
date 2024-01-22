using System.Data;
using Dapper;
using Didar.Common.WebFramework;
using Mapster;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.CleanArchitecture.Application.Features.Videos.Repositories;
using Melad.CleanArchitecture.Infrastructure.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.CommandHandlers;

public class SeeVideoCommandHandler : IRequestHandler<SeeVideoCommand>
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;
    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public SeeVideoCommandHandler(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("Didar");
    }

    public async Task Handle(SeeVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql = "INSERT INTO [DidarDan].[accUserBizDomainVideo] (VideoId, accUserBizDomainId) VALUES (@URL, @Rate)";

        throw new NotImplementedException();
    }
}