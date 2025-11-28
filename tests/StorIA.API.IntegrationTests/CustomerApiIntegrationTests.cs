using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StorIA.Core.Application.Features.Customers.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using Xunit;
using System.Linq;

namespace StorIA.API.IntegrationTests;

// Factory customizada que herda da base e configura o SQLite em memória
public class CustomWebApplicationFactory : IntegrationTestWebAppFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder); // Executa a configuração de autenticação da base

        builder.ConfigureServices(services =>
        {
            // Remove a configuração do DbContext da aplicação principal
            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));

            // Adiciona o DbContext usando SQLite em memória
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite("DataSource=file:inmemory?mode=memory&cache=shared");
            });

            // Garante que o banco de dados seja criado
            var sp = services.BuildServiceProvider();
            using (var scope = sp.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();
            }
        });
    }
}

public class CustomerApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CustomerApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateCustomer_And_GetCustomer_Should_Succeed()
    {
        // ARRANGE
        // Um comando para criar um novo cliente
        var createCustomerCommand = new CreateCustomerCommand
        {
            Name = "Test Customer",
            Email = "test@customer.com",
            PhoneNumber = "1234567890",
            Address = "123 Test St"
        };

        // ACT: PARTE 1 - Criar o Cliente
        // Envie um POST para o endpoint da API para criar o cliente
        var createResponse = await _client.PostAsJsonAsync("/api/v1/customers", createCustomerCommand);

        // ASSERT: PARTE 1
        // Verifique se a criação foi bem-sucedida e se o ID retornado é válido
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdCustomerDto = await createResponse.Content.ReadFromJsonAsync<CustomerDto>();
        createdCustomerDto.Should().NotBeNull();
        createdCustomerDto.Id.Should().NotBeEmpty();
        createdCustomerDto.Name.Should().Be(createCustomerCommand.Name);

        // ---

        // ACT: PARTE 2 - Obter o Cliente
        // Use o ID do cliente recém-criado para fazer um GET no endpoint
        var getResponse = await _client.GetAsync($"/api/v1/customers/{createdCustomerDto.Id}");

        // ASSERT: PARTE 2
        // Verifique se o cliente foi recuperado com sucesso e se os dados correspondem
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetchedCustomerDto = await getResponse.Content.ReadFromJsonAsync<CustomerDto>();
        fetchedCustomerDto.Should().NotBeNull();
        fetchedCustomerDto.Should().BeEquivalentTo(createdCustomerDto);
    }
}
