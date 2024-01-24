using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;

namespace Melad.CleanArchitecture.Application.Features.Videos.Commands;

public record AddVideoCommand(string URL,int Rate,string Thumbnail): IRequest<GetVideoDTO>;