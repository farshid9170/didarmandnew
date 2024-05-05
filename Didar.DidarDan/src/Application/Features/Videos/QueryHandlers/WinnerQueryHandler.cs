using Application.Features.Videos.DTO;
using Application.Features.Videos.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using Dapper;
using Didar.Common.WebFramework;

namespace Application.Features.Videos.QueryHandlers;
public class WinnerQueryHandler : IRequestHandler<WinnerQuery, GetWinnersResponseDto>
{
    private readonly SqlConnection _connection;
    private readonly PersianCalendar _persianDate = new();

    public WinnerQueryHandler(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("Didar"));
    }

    public async Task<GetWinnersResponseDto> Handle(WinnerQuery request, CancellationToken cancellationToken)
    {
        var items = new List<WinnerDto>();
        var lottery = await GetLotteryByKey(GetKey(request.date));
        if (lottery != null)
            items =  await GetLotteryWinners(lottery.Id);

        var (hasPrevious, hasNext) = await HasPreviousAndNextLottery(request.date);
        var title = GetTitleByKey(GetKey(request.date));

        return new GetWinnersResponseDto(items, hasNext, hasPrevious, title,lottery?.VideoUrl,lottery?.VideoThumbnail);
    }


    private async Task<(bool hasPrevious,bool hasNext)> HasPreviousAndNextLottery(DateTime date)
    {
        var previousCount = await _connection.QueryFirstAsync<int>($"SELECT COUNT(*) FROM DidarMand.Lottery WHERE PersianMonthAndYear = '{GetKey(date.AddMonths(-1))}'");
        var nextCount = await _connection.QueryFirstAsync<int>($"SELECT COUNT(*) FROM DidarMand.Lottery WHERE PersianMonthAndYear = '{GetKey(date.AddMonths(1))}'");
        
        return (previousCount > 0, nextCount > 0);
    }
    private async Task<List<WinnerDto>> GetLotteryWinners(int lotteryId)
    {
        var result = await _connection.QueryAsync<WinnerDto>($"SELECT FullName,CompanyName FROM [DidarMand].[LotteryWinner] WHERE LotteryId = {lotteryId} Order By Id DESC");
        return result.ToList();
    }

    private async Task<GetLotteryDto?> GetLotteryByKey(string key)
    {
        var getLotteryIdSql = $"SELECT Id ,VideoUrl ,VideoThumbnail FROM [DidarMand].Lottery WHERE PersianMonthAndYear = '{key}'";
        return await _connection.QueryFirstOrDefaultAsync<GetLotteryDto>(getLotteryIdSql);
    }

    private string GetKey(DateTime wonDate)
    {
        return _persianDate.GetYear(wonDate) + "_" + _persianDate.GetMonth(wonDate);
    }

    private string GetTitleByKey(string key)
    {
        var splitKey = key.Split('_');
        return splitKey[1] switch
        {
            "1" => splitKey[0] + " " + "فروردین ماه",
            "2" => splitKey[0] + " " + "اردیبهشت ماه",
            "3" => splitKey[0] + " " + "خرداد ماه",
            "4" => splitKey[0] + " " + "تیر ماه",
            "5" => splitKey[0] + " " + "مرداد ماه",
            "6" => splitKey[0] + " " + "شهریور ماه",
            "7" => splitKey[0] + " " + "مهر ماه",
            "8" => splitKey[0] + " " + "آبان ماه",
            "9" => splitKey[0] + " " + "آذر ماه",
            "10" => splitKey[0] + " " + "دی ماه",
            "11" => splitKey[0] + " " + "بهمن ماه",
            "12" => splitKey[0] + " " + "اسفند ماه",
            _ => ""
        };
    }
}
