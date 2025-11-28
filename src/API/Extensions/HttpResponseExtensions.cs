using System.IO;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;

namespace StorIA.API.Extensions
{
    /// <summary>
    /// Provides extension methods for the <see cref="HttpResponse"/> class.
    /// </summary>
    public static class HttpResponseExtensions
    {
        /// <summary>
        /// Reads the full response body as a string, ensuring the stream position is reset afterwards.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This method is designed for middleware that needs to inspect or cache the response body
        /// without preventing downstream components or the host from sending it to the client.
        /// </para>
        /// <para>
        /// It resets the stream position to 0 before and after reading.
        /// </para>
        /// </remarks>
        /// <param name="response">The HTTP response to read from.</param>
        /// <returns>The content of the response body as a string.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the response or its body is null.</exception>
        public static async Task<string> ReadFromResponseBodyAsync(this HttpResponse response)
        {
            // REWIND: Ensure we start reading from the beginning.
            response.Body.Seek(0, SeekOrigin.Begin);

            // LEAVE OPEN:
            // We must not close the stream here, as the host needs to send it to the client later.
            using (var reader = new StreamReader(response.Body, leaveOpen: true))
            {
                var body = await reader.ReadToEndAsync();

                // RESET:
                // Reset the position so the next consumer (or the host) can read it from the start.
                response.Body.Seek(0, SeekOrigin.Begin);

                return body;
            }
        }
    }
}
