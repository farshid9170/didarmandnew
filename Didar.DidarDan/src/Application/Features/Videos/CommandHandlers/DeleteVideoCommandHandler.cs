using System.Data;
using Dapper;
using Didar.Common.WebFramework;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.CommandHandlers;

public class DeleteVideoCommandHandler : IRequestHandler<DeleteVideoCommand>
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;
    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public DeleteVideoCommandHandler(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("Didar");
    }
    public async Task Handle(DeleteVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql =
            "DELETE FROM [DidarDan].[Videos] WHERE [Id] = @Id";
        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, request);
        if (rowsAffected < 1)
            throw new AppException("Can`t Remove");
    }
}