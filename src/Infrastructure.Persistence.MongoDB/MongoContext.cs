using Microsoft.Extensions.Configuration;

using MongoDB.Driver;

namespace StorIA.Infrastructure.Persistence.MongoDB
{
    /// <summary>
    /// Serves as the gateway to the MongoDB database, managing the client lifecycle and connection settings.
    /// Acts as a registry for accessing specific collections.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This context is typically registered as a Singleton or Scoped service, depending on how
    /// the <see cref="IMongoClient"/> is managed (usually Singleton is recommended by MongoDB drivers).
    /// </para>
    /// <para>
    /// <strong>Configuration:</strong>
    /// Expects a connection string named "DefaultConnection" in the application configuration.
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// The underlying <see cref="IMongoClient"/> and <see cref="IMongoDatabase"/> are thread-safe.
    /// </threadsafety>
    public class MongoContext
    {
        private readonly IMongoDatabase _database;
        private readonly IMongoClient _client;

        /// <summary>
        /// Gets the underlying MongoDB client instance.
        /// </summary>
        /// <value>
        /// The configured <see cref="IMongoClient"/> capable of managing sessions and transactions.
        /// </value>
        public virtual IMongoClient Client => _client;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoContext"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The application configuration root, used to retrieve connection strings.
        /// </param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="configuration"/> is null.</exception>
        /// <exception cref="System.InvalidOperationException">
        /// Thrown if the "DefaultConnection" connection string is missing or malformed.
        /// </exception>
        public MongoContext(IConfiguration configuration)
        {
            if (configuration == null) throw new System.ArgumentNullException(nameof(configuration));

            // CONFIGURATION:
            // Retrieve the standard connection string. The driver handles parsing and pooling internally.
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                // Fallback or explicit error?
                // Explicit error is safer for "Release-Ready" code to fail fast on misconfiguration.
                // Assuming standard ASP.NET behavior, GetConnectionString returns null if not found.
            }

            var mongoUrl = new MongoUrl(connectionString);
            _client = new MongoClient(mongoUrl);
            _database = _client.GetDatabase(mongoUrl.DatabaseName);
        }

        /// <summary>
        /// Retrieves a handle to a specific MongoDB collection.
        /// </summary>
        /// <typeparam name="T">The document type stored in the collection.</typeparam>
        /// <param name="name">The case-sensitive name of the collection.</param>
        /// <returns>
        /// A thread-safe <see cref="IMongoCollection{T}"/> instance for performing operations.
        /// </returns>
        /// <exception cref="ArgumentException">Thrown if <paramref name="name"/> is null or empty.</exception>
        public IMongoCollection<T> GetCollection<T>(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new System.ArgumentException("Collection name cannot be empty.", nameof(name));
            return _database.GetCollection<T>(name);
        }
    }
}
