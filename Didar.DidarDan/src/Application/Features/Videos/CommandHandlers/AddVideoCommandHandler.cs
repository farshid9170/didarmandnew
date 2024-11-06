using Application.Features.Videos.Commands;
using Application.Features.Videos.DTO;
using Dapper;
using Didar.Common.WebFramework;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Application.Features.Videos.CommandHandlers;

public class AddVideoCommandHandler : IRequestHandler<AddVideoCommand, VideoDto>
{
    private readonly SqlConnection _connection;

    public AddVideoCommandHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<VideoDto> Handle(AddVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql = "INSERT INTO [DidarMand].[Videos] (URL, Rate,Thumbnail,Title,Description) VALUES (@URL, @Rate,@Thumbnail,@Title,@Description)";
        var rowsAffected = await _connection.ExecuteAsync(sql, request);
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert");
        var result =
            await _connection.QueryFirstAsync<VideoDto>("Select Top (1) * from [DidarMand].[Videos] Order By Id DESC");
        //await _connection.CloseAsync();
        return result;
    }
}