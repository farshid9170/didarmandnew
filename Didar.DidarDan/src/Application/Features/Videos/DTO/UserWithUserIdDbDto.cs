namespace Application.Features.Videos.DTO;

public record UserWithUserIdDbDto(string FullName,int UserRate,string PictureFileName,Guid UserId);