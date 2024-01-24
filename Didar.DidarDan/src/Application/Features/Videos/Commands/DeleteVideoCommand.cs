using MediatR;

namespace Melad.CleanArchitecture.Application.Features.Videos.Commands;

public record DeleteVideoCommand(int Id): IRequest;