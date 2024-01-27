using MediatR;

namespace Application.Features.Videos.Commands;

public record SeeVideoCommand(int VideoId,Guid accUserBizDomainId):IRequest;