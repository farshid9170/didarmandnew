namespace Application.Features.Videos.DTO
{
    public record AddWinnerRequestDto(List<AddWinnerDto> Winners, DateTime WonDate, string? VideoUrl);
}
