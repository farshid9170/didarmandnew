using Dapper;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.CleanArchitecture.Application.Features.Videos.Queries;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.QueryHandlers;

public class GetUserRatesByTenantQueryHandler : IRequestHandler<UserRateByTenantQuery, IReadOnlyList<GetUserRateByTenantDto>>
{
	private readonly SqlConnection _connection;

	public GetUserRatesByTenantQueryHandler(IConfiguration configuration)
	{
		_connection = new SqlConnection(configuration.GetConnectionString("Didar"));
	}

	public async Task<IReadOnlyList<GetUserRateByTenantDto>> Handle(UserRateByTenantQuery request,
		CancellationToken cancellationToken)
	{
		const string sql =
			"SELECT  CONCAT(PRMUser.FirstName, PRMUser.LastName) AS FullName, COALESCE(SUM(videos.Rate), 0) AS TotalRate, PRMUser.PictureFileName AS PictureFileName FROM [DidarDan].[Videos] videos RIGHT JOIN [DidarDan].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId RIGHT JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id RIGHT JOIN PRMUser ON accUserBizDomain.UserId = PRMUser.CommonUserId WHERE accUserBizDomain.BizDomainId = @TenantId GROUP BY CONCAT(PRMUser.FirstName, PRMUser.LastName), PRMUser.PictureFileName ORDER BY TotalRate DESC;";
		  var result = (await _connection.QueryAsync<GetUserDbDto>(sql, request)).Select(q=>new GetUserRateByTenantDto(q.FullName,q.TotalRate,q.PictureFileName)).ToList();
		await _connection.CloseAsync();
		return result;
	}
}