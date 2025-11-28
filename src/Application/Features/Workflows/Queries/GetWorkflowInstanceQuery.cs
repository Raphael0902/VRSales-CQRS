using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.Application.Features.Workflows.Queries
{
    /// <summary>
    /// Represents a query to retrieve the details of a specific workflow instance from the workflow engine.
    /// </summary>
    public class GetWorkflowInstanceQuery : IRequest<ZeebeProcessInstanceDto>
    {
        /// <summary>Gets or sets the unique identifier of the process instance in the Zeebe engine.</summary>
        public string ProcessInstanceId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Handles the <see cref="GetWorkflowInstanceQuery"/>.
    /// </summary>
    public class GetWorkflowInstanceQueryHandler : IRequestHandler<GetWorkflowInstanceQuery, ZeebeProcessInstanceDto>
    {
        private readonly IZeebeClient _zeebeClient;

        public GetWorkflowInstanceQueryHandler(IZeebeClient zeebeClient)
        {
            _zeebeClient = zeebeClient;
        }

        public async Task<ZeebeProcessInstanceDto> Handle(GetWorkflowInstanceQuery request, CancellationToken cancellationToken)
        {
            return await _zeebeClient.GetProcessInstance(request.ProcessInstanceId);
        }
    }
}
