using System.Data;
using Dapper;
using Didar.Common.WebFramework;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.Commands;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.CommandHandlers;

public class UpdateVideoCommandHandler: IRequestHandler<UpdateVideoCommand, GetVideoDTO>
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;
    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public UpdateVideoCommandHandler(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("Didar");
    }
    public async Task<GetVideoDTO> Handle(UpdateVideoCommand request, CancellationToken cancellationToken)
    {
        const string sql =
            "UPDATE [DidarDan].[Videos] SET [URL] = @URL , [Rate] = @Rate , [Thumbnail] = @Thumbnail where [Id] = @Id";
        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, request);
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert");
        return (await connection.QueryAsync<GetVideoDTO>("Select * from [DidarDan].[Videos] where [Id]=@Id  Order By Id DESC" , request))
            .First();
    }
}