using System.Data;
using Dapper;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.Common.WebFramework;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.CommandHandlers;

public class DeleteVideoCommandHandler : IRequestHandler<DeleteVideoCommand>
{
    private readonly SqlConnection _connection;
    public DeleteVideoCommandHandler(IConfiguration configuration)
    {
        _connection= new SqlConnection(configuration.GetConnectionString("Didar"));

    }
    public async Task Handle(DeleteVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql =
            "DELETE FROM [DidarDan].[Videos] WHERE [Id] = @Id";
        var rowsAffected = await _connection.ExecuteAsync(sql, request);
        await _connection.CloseAsync();
        if (rowsAffected < 1)
            throw new AppException("Can`t Remove");
    }
}