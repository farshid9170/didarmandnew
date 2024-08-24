using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Queries;

public record UserDetailQuery(Guid UserId, Guid TenantId) : IRequest<GetUserDetailDto>;