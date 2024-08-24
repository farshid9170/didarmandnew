namespace Application.Features.Videos.DTO;

public record UpdateVideoDto(int Id, string URL, int Rate, string Thumbnail, string Title, string Description);