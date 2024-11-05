using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Queries;

public record UserHelpSliderQuery(Guid UserId) : IRequest<UserHelpSliderDto>;