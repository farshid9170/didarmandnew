using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Queries;

public record WinnerQuery(DateTime date) : IRequest<GetWinnersResponseDto>;

