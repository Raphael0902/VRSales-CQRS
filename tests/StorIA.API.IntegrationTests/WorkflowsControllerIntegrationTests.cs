
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Application.Features.Workflows.Queries;
using StorIA.Core.Application.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class WorkflowsControllerIntegrationTests : BaseIntegrationTests
    {
        public WorkflowsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateWorkflow_WithValidRequest_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateWorkflowCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new CreateWorkflowRequestDto { Name = "Test Workflow" };

            // Act
            var response = await PostAsync("/api/v1/workflows", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task StartWorkflowInstance_WithValidRequest_ReturnsAccepted()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var instanceId = "instance-123";
            mediatorMock.Setup(m => m.Send(It.IsAny<StartWorkflowInstanceCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(instanceId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new Dictionary<string, object>();

            // Act
            var response = await PostAsync($"/api/v1/workflows/{Guid.NewGuid()}/instances", request);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Commands
{
    public class CreateWorkflowCommand : IRequest<Guid> {
        public CreateWorkflowCommand(string n, string t, string b, bool i){}
    }
    public class UpdateWorkflowCommand : IRequest {
        public UpdateWorkflowCommand(Guid id, string n, string t, string b, bool i){}
    }
    public class StartWorkflowInstanceCommand : IRequest<string> {
        public StartWorkflowInstanceCommand(Guid id, Dictionary<string, object> vars){}
    }
}

namespace StorIA.Core.Application.Queries
{
    public class GetWorkflowByIdQuery : IRequest<WorkflowDto> {
        public GetWorkflowByIdQuery(Guid id){}
    }
}
namespace StorIA.Application.Features.Workflows.Queries
{
    public class GetWorkflowInstanceQuery : IRequest<ZeebeProcessInstanceDto> {
        public string ProcessInstanceId { get; set; }
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class CreateWorkflowRequestDto { public string Name { get; set; } public string TriggerEvent { get; set; } public string BpmnDefinition { get; set; } public bool IsActive { get; set; } }
    public class UpdateWorkflowRequestDto { public string Name { get; set; } public string TriggerEvent { get; set; } public string BpmnDefinition { get; set; } public bool IsActive { get; set; } }
    public class WorkflowDto { }
    public class ZeebeProcessInstanceDto { }
}
