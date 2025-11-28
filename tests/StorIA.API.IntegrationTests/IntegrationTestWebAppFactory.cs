using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace StorIA.API.IntegrationTests;

/// <summary>
/// Uma classe base para WebApplicationFactory usada em testes de integração.
/// Esta classe centraliza a configuração comum, como a substituição da autenticação
/// real por um esquema de teste, aderindo ao princípio DRY.
/// </summary>
/// <typeparam name="TProgram">A classe de entrada da aplicação (geralmente Program).</typeparam>
public class IntegrationTestWebAppFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Substitui a autenticação JWT padrão por um handler de teste.
            // Isso garante que todos os testes que usam esta factory sejam
            // automaticamente autenticados com um usuário de teste predefinido.
            services.AddAuthentication(TestAuthHandler.TestAuthenticationScheme)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.TestAuthenticationScheme, options => { });
        });
    }
}
