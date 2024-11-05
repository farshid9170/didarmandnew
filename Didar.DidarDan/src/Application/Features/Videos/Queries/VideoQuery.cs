using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Queries;

public record VideoQuery(Guid UserId) : IRequest<IReadOnlyList<GetAllVideoWithShowDto>>;