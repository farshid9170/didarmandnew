using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Commands;

public record UpdateVideoCommand(int Id, string URL, int Rate, string Thumbnail, string Title, string Description) : IRequest<VideoDto>;