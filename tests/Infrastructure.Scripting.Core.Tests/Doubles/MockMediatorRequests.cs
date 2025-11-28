using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Scripting.Core.Tests.Doubles
{
    // A command for testing
    public class MockCommand : IRequest<MockCommandResult>
    {
        public string? Data { get; set; }
    }

    public class MockCommandResult
    {
        public bool Success { get; set; }
    }

    public class MockCommandHandler : IRequestHandler<MockCommand, MockCommandResult>
    {
        public Task<MockCommandResult> Handle(MockCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new MockCommandResult { Success = true });
        }
    }

    // A query for testing
    public class MockQuery : IRequest<MockQueryResult>
    {
        public int Id { get; set; }
    }

    public class MockQueryResult
    {
        public string? ResultData { get; set; }
    }

    public class MockQueryHandler : IRequestHandler<MockQuery, MockQueryResult>
    {
        public Task<MockQueryResult> Handle(MockQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new MockQueryResult { ResultData = "Success" });
        }
    }

    // A request that is not a command or query, for negative testing
    public class InvalidRequest : IRequest { }
}
