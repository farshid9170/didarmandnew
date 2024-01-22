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

public class AddVideoCommandHandler : IRequestHandler<AddVideoCommand, GetVideoDTO>
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;
    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public AddVideoCommandHandler(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("Didar");
    }

    public async Task<GetVideoDTO> Handle(AddVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql = "INSERT INTO [DidarDan].[Videos] (URL, Rate) VALUES (@URL, @Rate)";
        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, request);
        if (rowsAffected < 1)
            throw new AppException("Can Not Insert To DataBase");
        return (await connection.QueryAsync<GetVideoDTO>("Select Top (1) * from [DidarDan].[Videos] Order By Id DESC"))
            .First();
    }
}