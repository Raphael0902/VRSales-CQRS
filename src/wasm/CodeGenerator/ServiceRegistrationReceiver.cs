
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;

namespace Wasm.CodeGenerator
{
    public class ServiceRegistrationReceiver : ISyntaxReceiver
    {
        public List<InvocationExpressionSyntax> CandidateInvocations { get; } = new List<InvocationExpressionSyntax>();

        public void OnVisitSyntaxNode(SyntaxNode syntaxNode)
        {
            // This receiver is intentionally simple. It collects all method invocation expressions.
            // The heavy lifting of filtering and semantic analysis is done in the generator's Execute method.
            // This is an efficient approach recommended by the Roslyn team.
            if (syntaxNode is InvocationExpressionSyntax invocationExpressionSyntax)
            {
                CandidateInvocations.Add(invocationExpressionSyntax);
            }
        }
    }
}
