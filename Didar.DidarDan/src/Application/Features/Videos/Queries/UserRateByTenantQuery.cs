using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Queries;

public record UserRateByTenantQuery(Guid TenantId) : IRequest<IReadOnlyList<GetUserRateByTenantDto>>;