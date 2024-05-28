using Application.Features.Videos.DTO;
using MediatR;

namespace Application.Features.Videos.Commands;

public record AddWinnersCommand(List<AddWinnerDto> Winners, DateTime WonDate, string? VideoUrl) : IRequest<List<WinnerDto>>;
