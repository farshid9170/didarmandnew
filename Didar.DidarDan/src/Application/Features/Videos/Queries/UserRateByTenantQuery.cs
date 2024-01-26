using MediatR;
using Melad.CleanArchitecture.Application.Features.Videos.DTO;

namespace Melad.CleanArchitecture.Application.Features.Videos.Queries;

public record UserRateByTenantQuery(Guid TenantId): IRequest<IReadOnlyList<GetUserRateByTenantDto>>;