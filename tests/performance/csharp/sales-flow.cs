// Functional equivalent of the k6 script in C#
// Simulates end-to-end sales workflow using async HTTP requests
// Steps:
// 1. Authenticate (JWT)
// 2. Create Quote
// 3. Accept Quote
// 4. Create Sales Order
// 5. Bill Sales Order

using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SalesWorkflowTest
{
    internal static class Program
    {
        private static readonly HttpClient Client = new();

        // --- Configuration ---
        private const string ApiBaseUrl = "http://storia-api-perf:8080";
        private const string UserEmail = "admin@storia.com";
        private const string UserPassword = "Password123!";
        private const string TenantId = "c2e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a";
        private const string CustomerId = "a1e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a";
        private const string ItemId = "b1e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a";

        private static async Task Main()
        {
            try
            {
                Console.WriteLine("=== Starting Sales Workflow ===");
                var token = await AuthenticateAsync();
                if (token == null) return;

                var quoteId = await CreateQuoteAsync(token);
                if (quoteId == null) return;

                await AcceptQuoteAsync(token, quoteId);
                var orderId = await CreateSalesOrderAsync(token, quoteId);
                if (orderId == null) return;

                await BillSalesOrderAsync(token, orderId);

                Console.WriteLine("=== Workflow completed successfully ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }

        private static async Task<string?> AuthenticateAsync()
        {
            Console.WriteLine("-> Authenticate");
            var payload = JsonSerializer.Serialize(new { email = UserEmail, password = UserPassword });
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            using var res = await Client.PostAsync($"{ApiBaseUrl}/api/auth/login", content);
            if (!res.IsSuccessStatusCode)
            {
                Console.WriteLine($"Login failed ({res.StatusCode})");
                return null;
            }

            var json = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("accessToken").GetString();
            Console.WriteLine($"Token: {token?.Substring(0, 20)}...");
            return token;
        }

        private static async Task<string?> CreateQuoteAsync(string token)
        {
            Console.WriteLine("-> Create Quote");
            var validUntil = DateTime.UtcNow.AddDays(7).ToString("O");
            var payload = new
            {
                tenantId = TenantId,
                customerId = CustomerId,
                validUntil,
                lineItems = new[]
                {
                    new
                    {
                        itemId = ItemId,
                        description = "Test Item",
                        quantity = 2,
                        unitPrice = 50.0
                    }
                }
            };

            var req = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}/api/sales/quotes")
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var res = await Client.SendAsync(req);
            if (!res.IsSuccessStatusCode)
            {
                Console.WriteLine($"Create quote failed ({res.StatusCode})");
                return null;
            }

            var quoteId = await res.Content.ReadAsStringAsync();
            Console.WriteLine($"Quote ID: {quoteId}");
            return quoteId.Trim('"');
        }

        private static async Task AcceptQuoteAsync(string token, string quoteId)
        {
            Console.WriteLine("-> Accept Quote");
            var req = new HttpRequestMessage(HttpMethod.Put, $"{ApiBaseUrl}/api/sales/quotes/{quoteId}/accept");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var res = await Client.SendAsync(req);
            Console.WriteLine($"Accept Quote -> {res.StatusCode}");
        }

        private static async Task<string?> CreateSalesOrderAsync(string token, string quoteId)
        {
            Console.WriteLine("-> Create Sales Order");
            var address = new
            {
                street = "123 Main St",
                city = "Anytown",
                state = "CA",
                postalCode = "12345",
                country = "USA"
            };

            var payload = new
            {
                tenantId = TenantId,
                shippingAddress = address,
                billingAddress = address
            };

            var req = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}/api/sales/orders/from-quote/{quoteId}")
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var res = await Client.SendAsync(req);
            if (!res.IsSuccessStatusCode)
            {
                Console.WriteLine($"Create Sales Order failed ({res.StatusCode})");
                return null;
            }

            var orderId = await res.Content.ReadAsStringAsync();
            Console.WriteLine($"Sales Order ID: {orderId}");
            return orderId.Trim('"');
        }

        private static async Task BillSalesOrderAsync(string token, string orderId)
        {
            Console.WriteLine("-> Bill Sales Order");
            var req = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}/api/sales/orders/{orderId}/bill");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var res = await Client.SendAsync(req);
            Console.WriteLine($"Bill Sales Order -> {res.StatusCode}");
        }
    }
}
