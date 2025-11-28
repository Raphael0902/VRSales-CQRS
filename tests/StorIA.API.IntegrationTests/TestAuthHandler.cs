using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace StorIA.API.IntegrationTests;

/// <summary>
/// Um manipulador de autenticação customizado para testes de integração.
/// Ele ignora o processo de validação de token real e cria um ClaimsPrincipal
/// pré-definido, simulando um usuário autenticado com sucesso.
/// </summary>
public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string TestAuthenticationScheme = "Test";

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Cria um conjunto de claims para o usuário de teste.
        // Você pode customizar isso para simular diferentes usuários/roles.
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "test-user-id"),
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "Admin"),
            // Adicione a claim de tenant, crucial para a aplicação
            new Claim("tenant_id", "c2e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a")
        };
        var identity = new ClaimsIdentity(claims, TestAuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, TestAuthenticationScheme);

        // Retorna um resultado de sucesso com o ticket de autenticação.
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
