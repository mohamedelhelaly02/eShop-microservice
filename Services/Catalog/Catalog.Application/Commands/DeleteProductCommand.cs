namespace Catalog.Application.Commands;

using MediatR;

public sealed record DeleteProductCommand(string Id) : IRequest<bool>;