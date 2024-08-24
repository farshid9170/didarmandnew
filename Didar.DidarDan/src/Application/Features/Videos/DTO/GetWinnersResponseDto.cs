namespace Application.Features.Videos.DTO;

public record GetWinnersResponseDto(IReadOnlyList<WinnerDto> items, bool hasNextResult, bool hasPreviousResult, string title, string? videoUrl, string? VideoThumbnail);
