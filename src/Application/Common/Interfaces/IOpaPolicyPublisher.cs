using System.Threading;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Core.Application.Common.Interfaces;

/// <summary>
/// Defines a contract for a service that publishes authorization policies
/// to a Policy Decision Point (PDP), such as the Open Policy Agent (OPA).
/// </summary>
/// <remarks>
/// This interface abstracts the mechanism for deploying and updating authorization policies
/// within the PDP. In a dynamic, policy-driven system, it's essential to have a way to
/// programmatically update the rules that govern access control without redeploying the
/// application. Implementations of this service will handle the specifics of communicating
/// with the PDP's management API (e.g., via RESTful calls to OPA's policy API).
/// </remarks>
public interface IOpaPolicyPublisher
{
    /// <summary>
    /// Asynchronously publishes a policy to the configured Policy Decision Point.
    /// This typically involves an API call to the PDP's policy management endpoint,
    /// creating or overwriting the policy definition.
    /// </summary>
    /// <param name="policy">
    /// The <see cref="Policy"/> object to be published. This object contains the policy
    /// identifier and its content (e.g., a Rego script).
    /// Pre-condition: Must not be null.
    /// </param>
    /// <param name="cancellationToken">
    /// A <see cref="CancellationToken"/> to observe while waiting for the task to complete.
    /// </param>
    /// <returns>A <see cref="Task"/> that represents the asynchronous publish operation.</returns>
    /// <exception cref="System.Net.Http.HttpRequestException">
    /// Thrown if the underlying HTTP call to the PDP fails.
    /// </exception>
    /// <exception cref="System.ArgumentException">
    /// Thrown if the provided policy object is invalid or malformed.
    /// </exception>
    Task PublishAsync(Policy policy, CancellationToken cancellationToken);
}
