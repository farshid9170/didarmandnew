using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;

namespace Melad.CleanArchitecture.Application.Features.Videos.Queries;

public record UserDetailQuery(Guid UserId,Guid TenantId): IRequest<GetUserDetailDto>;