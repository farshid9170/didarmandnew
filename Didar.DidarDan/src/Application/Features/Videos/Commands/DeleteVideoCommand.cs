using MediatR;

namespace Application.Features.Videos.Commands;

public record DeleteVideoCommand(int Id) : IRequest;