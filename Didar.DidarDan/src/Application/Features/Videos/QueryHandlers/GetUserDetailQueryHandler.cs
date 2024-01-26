using Dapper;
using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;
using Melad.CleanArchitecture.Application.Features.Videos.Queries;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Melad.CleanArchitecture.Application.Features.Videos.QueryHandlers;

public class GetUserDetailQueryHandler : IRequestHandler<UserDetailQuery, GetUserDetailDto>
{
	private readonly SqlConnection _connection;

	public GetUserDetailQueryHandler(IConfiguration configuration)
	{
		_connection = new SqlConnection(configuration.GetConnectionString("Didar"));
	}

	public async Task<GetUserDetailDto> Handle(UserDetailQuery request,
		CancellationToken cancellationToken)
	{
		const string getUserDetailAndRateSql =
			"SELECT CONCAT(PRMUser.FirstName, PRMUser.LastName) AS FullName, SUM(videos.Rate) AS TotalRate, PictureFileName FROM [DidarDan].[Videos] videos JOIN [DidarDan].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id JOIN PRMUser ON accUserBizDomain.UserId = PRMUser.CommonUserId WHERE accUserBizDomain.UserId = @UserId GROUP BY CONCAT(PRMUser.FirstName, PRMUser.LastName),PictureFileName;";

		const string getUserNotFoundDetailAndRateSql =
			"SELECT CONCAT(PRMUser.FirstName, PRMUser.LastName) AS FullName,TotalRate =0,PictureFileName FROM  PRMUser  WHERE PRMUser.CommonUserId= @UserId;";

		const string baseGetUserTenantRateSql =
			"WITH UserRates AS (SELECT accUserBizDomain.UserId, RANK() OVER (ORDER BY SUM(videos.Rate) DESC) AS Rank FROM [DidarDan].[Videos] videos JOIN [DidarDan].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id WHERE accUserBizDomain.BizDomainId = (SELECT BizDomainId FROM accUserBizDomain WHERE UserId = @UserId and BizDomainId=@TenantId) GROUP BY accUserBizDomain.UserId)";

		var getUserTenantRateSql =
			string.Concat(baseGetUserTenantRateSql, "SELECT Rank FROM UserRates WHERE UserId=@UserId;");

		var getUserNotFoundTenantRateSql =
			string.Concat(baseGetUserTenantRateSql, "SELECT Max(Rank) + 1 AS Rank FROM UserRates ORDER BY Rank DESC;");

		const string getUserGlobalRateSql =
			"WITH UserRates AS (SELECT accUserBizDomain.UserId, RANK() OVER (ORDER BY SUM(videos.Rate) DESC) AS Rank FROM [DidarDan].[Videos] videos JOIN [DidarDan].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id GROUP BY accUserBizDomain.UserId) SELECT Rank FROM UserRates WHERE UserId=@UserId;";

		const string getUserNotFoundGlobalRateSql =
			"WITH UserRates AS (SELECT accUserBizDomain.UserId, RANK() OVER (ORDER BY SUM(videos.Rate) DESC) AS Rank FROM [DidarDan].[Videos] videos JOIN [DidarDan].[accUserBizDomainVideo] accDomainVideo ON videos.Id = accDomainVideo.VideoId JOIN accUserBizDomain ON accDomainVideo.accUserBizDomainId = accUserBizDomain.Id GROUP BY accUserBizDomain.UserId) SELECT Max(Rank) + 1 as Rank FROM UserRates ";

		var sql = string.Concat(getUserDetailAndRateSql, getUserTenantRateSql, getUserGlobalRateSql);
		var sqlNotFound = string.Concat(getUserNotFoundDetailAndRateSql, getUserNotFoundTenantRateSql,
			getUserNotFoundGlobalRateSql);

		await using var multi = await _connection.QueryMultipleAsync(sql, request);
		var getUserDetailAndRate = (await multi.ReadFirstOrDefaultAsync<GetUserDbDto>());
		var getUserTenantRate = (await multi.ReadFirstOrDefaultAsync<GetUserRateDbDto>());
		var getUserGlobalRate = (await multi.ReadFirstOrDefaultAsync<GetUserRateDbDto>());

		if (getUserDetailAndRate is null)
		{
			await using var multiNotFound = await _connection.QueryMultipleAsync(sqlNotFound, request);
			getUserDetailAndRate ??= await multiNotFound.ReadFirstAsync<GetUserDbDto>();
			getUserTenantRate ??= await multiNotFound.ReadFirstOrDefaultAsync<GetUserRateDbDto>();
			getUserGlobalRate ??= await multiNotFound.ReadFirstOrDefaultAsync<GetUserRateDbDto>();
		}

		await _connection.CloseAsync();
		return new GetUserDetailDto(getUserDetailAndRate?.FullName, getUserDetailAndRate?.TotalRate ?? 0,
			getUserDetailAndRate?.PictureFileName ?? "",getUserTenantRate?.Rank ?? 0, getUserGlobalRate?.Rank ?? 0);
	}
}