namespace Application.Features.Videos.DTO;

public record VideoDto(int Id, string URL, int Rate, string Thumbnail, string Title, string Description, bool isPinned);