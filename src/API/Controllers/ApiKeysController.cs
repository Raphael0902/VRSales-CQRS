using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Api.Models;

namespace StorIA.Api.Controllers
{
    /// <summary>
    /// Controller for managing API Keys used for machine-to-machine authentication.
    /// </summary>
    /// <remarks>
    /// <para>
    /// API Keys allow external systems to authenticate without user interaction.
    /// Access to this controller is restricted to Administrators.
    /// </para>
    /// </remarks>
    [ApiController]
    [Route("api/apikeys")]
    [Authorize(Roles = "Admin")]
    public class ApiKeysController : ControllerBase
    {
        // IN-MEMORY STORE:
        // For demonstration purposes, keys are stored in a static list.
        // In production, this should be replaced by a database repository.
        private static readonly List<ApiKey> _apiKeys = new List<ApiKey>();
        private static int _nextId = 1;

        /// <summary>
        /// Request model for creating a new API Key.
        /// </summary>
        public class CreateApiKeyRequest
        {
            /// <summary>
            /// A description for the key (e.g., "Integration with ERP").
            /// </summary>
            public required string Description { get; set; }
        }

        /// <summary>
        /// Retrieves all active API keys.
        /// </summary>
        /// <returns>A list of API keys.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<ApiKey>> GetApiKeys()
        {
            return Ok(_apiKeys);
        }

        /// <summary>
        /// Retrieves a specific API key by its ID.
        /// </summary>
        /// <param name="id">The key ID.</param>
        /// <returns>The API key details.</returns>
        [HttpGet("{id}")]
        public ActionResult<ApiKey> GetApiKey(int id)
        {
            var apiKey = _apiKeys.FirstOrDefault(k => k.Id == id);
            if (apiKey == null)
            {
                return NotFound();
            }
            return Ok(apiKey);
        }

        /// <summary>
        /// Generates and registers a new API key.
        /// </summary>
        /// <param name="request">The creation parameters.</param>
        /// <returns>The created API key.</returns>
        [HttpPost]
        public ActionResult<ApiKey> PostApiKey([FromBody] CreateApiKeyRequest request)
        {
            var apiKey = new ApiKey
            {
                Id = _nextId++,
                Key = GenerateApiKey(),
                Description = request.Description
            };
            _apiKeys.Add(apiKey);
            return CreatedAtAction(nameof(GetApiKey), new { id = apiKey.Id }, apiKey);
        }

        /// <summary>
        /// Revokes (deletes) an API key.
        /// </summary>
        /// <param name="id">The key ID.</param>
        /// <returns>No Content.</returns>
        [HttpDelete("{id}")]
        public IActionResult DeleteApiKey(int id)
        {
            var apiKey = _apiKeys.FirstOrDefault(k => k.Id == id);
            if (apiKey == null)
            {
                return NotFound();
            }

            _apiKeys.Remove(apiKey);

            return NoContent();
        }

        /// <summary>
        /// Generates a cryptographically strong random key.
        /// </summary>
        /// <returns>A Base64 encoded string.</returns>
        private string GenerateApiKey()
        {
            var key = new byte[32];
            using (var generator = RandomNumberGenerator.Create())
            {
                generator.GetBytes(key);
            }
            return Convert.ToBase64String(key);
        }
    }
}
