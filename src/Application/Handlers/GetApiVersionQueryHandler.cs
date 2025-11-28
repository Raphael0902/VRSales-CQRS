using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Queries;

namespace StorIA.Core.Application.Handlers;

/// <summary>
/// Handles the <see cref="GetApiVersionQuery"/> to retrieve the current API version.
/// </summary>
public class GetApiVersionQueryHandler : IRequestHandler<GetApiVersionQuery, string>
{
    /// <summary>
    /// Handles the request to get the API version.
    /// </summary>
    /// <param name="request">The query request object.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A string representing the current API version.</returns>
    /// <remarks>
    /// In a production application, this version number should be read from assembly metadata,
    /// a configuration file, or an environment variable to ensure it is always up-to-date
    /// with the deployed build.
    /// </remarks>
    public Task<string> Handle(GetApiVersionQuery request, CancellationToken cancellationToken)
    {
        // In a real application, this would come from assembly metadata or a config file.
        return Task.FromResult("1.0.0-wasm");
    }
}
