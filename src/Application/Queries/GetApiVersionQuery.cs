using MediatR;

namespace StorIA.Core.Application.Queries;

public record GetApiVersionQuery() : IRequest<string>;
