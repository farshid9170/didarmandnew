namespace Melad.CleanArchitecture.Application.Features.Videos.DTO;

public record SeeVideoResponseDto(int id,string URL,int Rate,string Thumbnail,bool IsWatched);