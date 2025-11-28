# Testing Guide: API Project

This document provides conceptual guidelines for writing tests for the `API` project. These tests should be **in-memory integration tests** that validate the web layer, including controllers, routing, model binding, and authentication/authorization, while isolating it from the underlying application logic.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)
    -   [Setting up the Test Host](#setting-up-the-test-host)
    -   [Testing a Controller Endpoint](#testing-a-controller-endpoint)
    -   [Handling Authentication](#handling-authentication)
4.  [Key Tools](#key-tools)

---

### Testing Philosophy

Tests for the API project should treat the API as a "gray box". We send real HTTP requests to an in-memory test server and assert on the HTTP responses. This validates the entire ASP.NET Core pipeline (middleware, routing, filters, etc.).

Crucially, the API's primary dependency—the `IMediator` interface for the application layer—should be **mocked**. This isolates the API tests from the business logic, ensuring they are fast and focused only on web layer concerns.

---

### What to Test

-   **Controller Actions:** Ensure that a request to a specific route correctly invokes the intended controller action.
-   **Model Binding and Validation:** Verify that valid request bodies are correctly bound and that invalid models result in a `400 Bad Request` response.
-   **Status Codes and Responses:** Check that controller actions return the correct HTTP status codes (e.g., `200 OK`, `201 Created`, `404 Not Found`).
-   **Authorization:** Test that endpoints protected with authorization attributes (e.g., `[Authorize]`, `[HasPermission]`) correctly return `401 Unauthorized` or `403 Forbidden` for users without the proper credentials or permissions.
-   **Middleware:** If custom middleware is used, its effects on the request/response pipeline can be tested here.

---

### How to Write Tests (Conceptual)

#### Setting up the Test Host

The core of API testing is the `WebApplicationFactory`. A custom factory should be created to override the application's service registrations for the test environment.

**Pseudo-code Example: Custom Factory**

```csharp
public class MyTestWebApplicationFactory : WebApplicationFactory<Program> // 'Program' is the main API entry point
{
    public Mock<IMediator> MediatorMock { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // 1. Remove the real IMediator registration.
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IMediator));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // 2. Add the mock IMediator.
            services.AddSingleton(MediatorMock.Object);

            // 3. (Optional) Set up a test authentication scheme.
            services.AddAuthentication("Test").AddScheme<...>(...);
        });
    }
}
```

#### Testing a Controller Endpoint

Tests use an `HttpClient` created by the factory to send requests. The mock `IMediator` is configured to return a specific result, and the test asserts that the controller action produces the correct `HttpResponseMessage`.

**Pseudo-code Example:**

```csharp
public class MyControllerTests : IClassFixture<MyTestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly Mock<IMediator> _mediatorMock;

    public MyControllerTests(MyTestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _mediatorMock = factory.MediatorMock;
    }

    [Fact]
    public async Task GET_Endpoint_Should_ReturnOk_When_DataExists()
    {
        // Arrange
        // 1. Configure the mock Mediator to return a specific DTO.
        var expectedDto = new MyDto { Id = "123", Name = "Test" };
        _mediatorMock.Setup(m => m.Send(It.IsAny<MyQuery>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(expectedDto);

        // Act
        // 2. Send a real HTTP request to the in-memory server.
        var response = await _client.GetAsync("/api/v1/my-resource/123");

        // Assert
        // 3. Verify the HTTP status code and the response body.
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var actualDto = await response.Content.ReadFromJsonAsync<MyDto>();
        actualDto.Should().BeEquivalentTo(expectedDto);
    }
}
```

#### Handling Authentication

For secured endpoints, tests must simulate an authenticated user. This is best achieved by creating a custom `AuthenticationHandler` that returns a pre-defined `ClaimsPrincipal` with the necessary claims (e.g., roles, permissions) for the test. This handler is registered as part of the test authentication scheme in the custom factory.

---

### Key Tools

-   **xUnit:** Testing framework.
-   **Microsoft.AspNetCore.Mvc.Testing:** For the `WebApplicationFactory`.
-   **Moq:** For mocking `IMediator` and other dependencies.
-   **FluentAssertions:** For readable assertions on HTTP responses and DTOs.
