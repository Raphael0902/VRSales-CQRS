# Testing Guide: Observability Infrastructure

This document provides conceptual guidelines for writing tests for the `Infrastructure.Observability` project. The goal is to verify that our observability stack—including logging, tracing, metrics, and health checks—is correctly configured and integrated into the application.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)

---

### Testing Philosophy

Tests for the observability infrastructure are **configuration and integration tests**. They ensure that when the `AddObservabilityServices` and `UseObservability` extension methods are called, the correct services are registered in the Dependency Injection (DI) container and the necessary middleware and endpoints are exposed.

We use `WebApplicationFactory` to host a minimal, in-memory web application. This allows us to inspect the DI container and make real HTTP requests to the configured endpoints (e.g., `/health`, `/metrics`).

---

### What to Test

-   **Service Registration:** Verify that key services, such as the OpenTelemetry `TracerProvider`, are correctly registered in the DI container.
-   **Endpoint Exposure:** Confirm that the health check (`/health`) and Prometheus metrics (`/metrics`) endpoints are mapped and return a successful status code.
-   **Configuration-Based Behavior:** Test that services are registered conditionally based on application configuration (e.g., ensuring the Jaeger exporter is added only when enabled in settings).

---

### How to Write Tests (Conceptual)

The primary tool is `WebApplicationFactory` configured with a minimal `TestStartup` class that does nothing but call the extension methods being tested.

**Pseudo-code Example:**

```csharp
public class ObservabilityExtensionsTests
{
    // A minimal startup class to host the services being tested
    private class TestStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Call the extension method under test
            services.AddObservabilityServices(new ConfigurationBuilder().Build());
        }

        public void Configure(IApplicationBuilder app)
        {
            app.UseRouting();
            // Call the other extension method under test
            app.UseObservability();
        }
    }

    [Fact]
    public async Task ObservabilityExtensions_Should_RegisterServicesAndExposeEndpoints()
    {
        // ARRANGE
        // 1. Create a WebApplicationFactory using the TestStartup
        var factory = new WebApplicationFactory<TestStartup>();
        var client = factory.CreateClient();

        // ACT & ASSERT

        // 2. Check that key services were registered in the DI container
        var tracerProvider = factory.Services.GetService(typeof(TracerProvider));
        tracerProvider.Should().NotBeNull();

        // 3. Check that the /health endpoint is available and returns OK
        var healthResponse = await client.GetAsync("/health");
        healthResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. Check that the /metrics endpoint is available and returns OK
        var metricsResponse = await client.GetAsync("/metrics");
        metricsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
```
