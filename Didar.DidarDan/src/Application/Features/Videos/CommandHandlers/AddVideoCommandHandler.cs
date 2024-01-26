using System.Data;
using Dapper;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.Common.WebFramework;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.CommandHandlers;

public class AddVideoCommandHandler : IRequestHandler<AddVideoCommand, VideoDto>
{
    private readonly SqlConnection _connection;

    public AddVideoCommandHandler(IConfiguration configuration)
    {
        _connection= new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<VideoDto> Handle(AddVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql = "INSERT INTO [DidarDan].[Videos] (URL, Rate,Thumbnail) VALUES (@URL, @Rate,@Thumbnail)";
        var rowsAffected = await _connection.ExecuteAsync(sql, request);
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert");
        var result =
            await _connection.QueryFirstAsync<VideoDto>("Select Top (1) * from [DidarDan].[Videos] Order By Id DESC");
        await _connection.CloseAsync();
        return result;
    }
}