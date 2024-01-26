using System.Data;
using Dapper;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.Common.WebFramework;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.CommandHandlers;

public class UpdateVideoCommandHandler: IRequestHandler<UpdateVideoCommand, VideoDto>
{
    private readonly SqlConnection _connection;
    public UpdateVideoCommandHandler(IConfiguration configuration)
    {
        _connection= new SqlConnection(configuration.GetConnectionString("Didar"));

    }
    public async Task<VideoDto> Handle(UpdateVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql =
            "UPDATE [DidarDan].[Videos] SET [URL] = @URL , [Rate] = @Rate , [Thumbnail] = @Thumbnail where [Id] = @Id";
        var rowsAffected = await _connection.ExecuteAsync(sql, request);
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert");
        var result =
            await _connection.QueryFirstAsync<VideoDto>(
                "Select * from [DidarDan].[Videos] where [Id]=@Id  Order By Id DESC", request);
        await _connection.CloseAsync();
        return result;
    }
}