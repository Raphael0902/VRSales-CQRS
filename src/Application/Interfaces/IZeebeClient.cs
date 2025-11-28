using System.Collections.Generic;
using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces
{
    public interface IZeebeClient
    {
        Task<string> StartWorkflowInstance(string bpmnProcessId, object variables);
        Task<ZeebeProcessInstanceDto> GetProcessInstance(string processInstanceId);
    }

    public class ZeebeProcessInstanceDto
    {
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ProcessDefinitionId { get; set; } = string.Empty;
        public List<ZeebeVariableDto> Variables { get; set; } = new();
    }

    public class ZeebeVariableDto
    {
        public string Name { get; set; } = string.Empty;
        public object Value { get; set; } = new();
    }
}
