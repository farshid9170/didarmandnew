using MediatR;

namespace Melad.CleanArchitecture.Application.Features.Videos.Commands;

public record SeeVideoCommand(int VideoId,Guid accUserBizDomainId):IRequest;