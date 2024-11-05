namespace Application.Features.Videos.DTO;

public record AddVideoDto(string URL, int Rate, string Thumbnail, string Title, string Description);