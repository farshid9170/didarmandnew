using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Commands;

public record AddVideoCommand(string URL,int Rate,string Thumbnail): IRequest<VideoDto>;