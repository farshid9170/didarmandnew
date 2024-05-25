using Application.Features.Videos.Commands;
using Application.Features.Videos.DTO;
using Azure.Core;
using Dapper;
using Didar.Common.WebFramework;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text;

namespace Application.Features.Videos.CommandHandlers;

public class AddWinnersCommandHandler : IRequestHandler<AddWinnersCommand, List<WinnerDto>>
{
    private readonly SqlConnection _connection;
    private readonly PersianCalendar _persianDate = new();

    public AddWinnersCommandHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<List<WinnerDto>> Handle(AddWinnersCommand request, CancellationToken cancellationToken)
    {
        var lottery = await GetLotteryByDate(request.WonDate) ?? await AddLottery(request.WonDate,request.VideoUrl);

        await AddLotteryWinners(request.Winners, lottery.Id);
        var result = await GetLotteryWinners(lottery.Id);
        await _connection.CloseAsync();
        return result;
    }

    private async Task<List<WinnerDto>> GetLotteryWinners(int lotteryId)
    {
        var result = await _connection.QueryAsync<WinnerDto>($"SELECT FullName,CompanyName FROM [DidarMand].[LotteryWinner] WHERE LotteryId = {lotteryId} Order By Id DESC");
        return result.ToList();
    }
    private async Task AddLotteryWinners(List<AddWinnerDto> winners,int lotteryId)
    {
        var sb = new StringBuilder("INSERT INTO [DidarMand].LotteryWinner(FullName,CompanyName,CreationDate,LastModifyDate,LotteryId) VALUES");
        foreach (var winner in winners)
        {
            sb.Append($"(N'{winner.FullName}',N'{winner.CompanyName}',GETDATE(),NULL,{lotteryId}),");
        }

        sb.Remove(sb.Length - 1, 1);
        var rowsAffected = await _connection.ExecuteAsync(sb.ToString());
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert Lottery Winners");
    }

    private async Task<GetLotteryDto> AddLottery(DateTime wonDate,string? videoUrl)
    {
        var url = videoUrl != null ? "'" + videoUrl + "'" : "NULL";
        var addLotterySql = $"INSERT INTO [DidarMand].Lottery(PersianMonthAndYear,CreationDate,LastModifyDate,VideoUrl)VALUES('{GetKey(wonDate)}',GETDATE(),NULL,{url})";
        var rowsAffected = await _connection.ExecuteAsync(addLotterySql);
        if (rowsAffected < 1)
            throw new AppException("Can`t Insert Lottery");
        return await GetLotteryByDate(wonDate);
    }

    private async Task<GetLotteryDto?> GetLotteryByDate(DateTime wonDate)
    {
        var getLotteryIdSql = $"SELECT Id ,VideoUrl,VideoThumbnail FROM [DidarMand].Lottery WHERE PersianMonthAndYear = '{GetKey(wonDate)}'";
        return await _connection.QueryFirstOrDefaultAsync<GetLotteryDto>(getLotteryIdSql);
    }

    private string GetKey(DateTime wonDate)
    {
        return _persianDate.GetYear(wonDate) + "_" + _persianDate.GetMonth(wonDate);
    }
}
