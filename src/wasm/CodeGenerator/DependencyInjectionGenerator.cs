
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Wasm.CodeGenerator
{
    [Generator]
    public class DependencyInjectionGenerator : ISourceGenerator
    {
        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new ServiceRegistrationReceiver());
        }

        public void Execute(GeneratorExecutionContext context)
        {
            if (!(context.SyntaxReceiver is ServiceRegistrationReceiver receiver))
                return;

            var compilation = context.Compilation;
            var serviceRegistrations = new HashSet<string>();

            // This logic is a direct port from the NativeAOT generator.
            // It inspects the syntax tree for all service registration calls.
            foreach (var invocation in receiver.CandidateInvocations)
            {
                var semanticModel = compilation.GetSemanticModel(invocation.SyntaxTree);
                if (!(semanticModel.GetSymbolInfo(invocation).Symbol is IMethodSymbol methodSymbol)) continue;

                if (methodSymbol.ReceiverType?.ToDisplayString() != "Microsoft.Extensions.DependencyInjection.IServiceCollection") continue;

                var methodName = methodSymbol.Name;
                if (!methodName.StartsWith("Add")) continue;

                if (methodSymbol.IsGenericMethod && methodSymbol.TypeArguments.Length == 2)
                {
                    var interfaceType = methodSymbol.TypeArguments[0].ToDisplayString();
                    var implementationType = methodSymbol.TypeArguments[1].ToDisplayString();
                    serviceRegistrations.Add($"services.{methodName}<{interfaceType}, {implementationType}>();");
                }
                else if (!methodSymbol.IsGenericMethod && methodSymbol.Parameters.Length >= 1)
                {
                     // Simplified logic for non-generic methods like AddHttpClient, etc.
                     // For this generator, we are primarily interested in the core service registrations.
                     // A more advanced version could inspect arguments more deeply.
                }
            }

            var sourceBuilder = new StringBuilder();
            sourceBuilder.AppendLine("// Auto-generated code by Wasm.CodeGenerator.DependencyInjectionGenerator");
            sourceBuilder.AppendLine("using Microsoft.Extensions.DependencyInjection;");
            sourceBuilder.AppendLine("using Microsoft.Extensions.Configuration;");
            sourceBuilder.AppendLine();
            sourceBuilder.AppendLine("public static class GeneratedWasmStrapper");
            sourceBuilder.AppendLine("{");
            sourceBuilder.AppendLine("    public static IServiceCollection AddGeneratedServices(this IServiceCollection services, IConfiguration configuration)");
            sourceBuilder.AppendLine("    {");

            foreach (var reg in serviceRegistrations.OrderBy(r => r))
            {
                sourceBuilder.AppendLine($"        {reg}");
            }

            sourceBuilder.AppendLine("        // Add any WASM-specific services here if necessary");
            sourceBuilder.AppendLine("        return services;");
            sourceBuilder.AppendLine("    }");
            sourceBuilder.AppendLine("}");

            context.AddSource("GeneratedWasmStrapper.g.cs", SourceText.From(sourceBuilder.ToString(), Encoding.UTF8));
        }
    }
}
