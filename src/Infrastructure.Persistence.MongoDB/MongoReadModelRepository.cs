using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

using MongoDB.Driver;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces.Repositories;

namespace StorIA.Infrastructure.Persistence.MongoDB
{
    /// <summary>
    /// Provides a generic repository for managing Read Models (Query Side) in MongoDB.
    /// </summary>
    /// <typeparam name="TReadModel">
    /// The type of the read model. Must be a class.
    /// </typeparam>
    /// <remarks>
    /// <para>
    /// <strong>Convention:</strong>
    /// Collection names are automatically derived by pluralizing the class name of <typeparamref name="TReadModel"/>
    /// (e.g., "User" -> "Users").
    /// </para>
    /// <para>
    /// <strong>Purpose:</strong>
    /// Optimized for query performance. These models are typically denormalized and
    /// updated asynchronously via domain event handlers (Projections).
    /// </para>
    /// </remarks>
    public class MongoReadModelRepository<TReadModel> : IReadModelRepository<TReadModel> where TReadModel : class
    {
        private readonly IMongoCollection<TReadModel> _collection;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoReadModelRepository{TReadModel}"/> class.
        /// </summary>
        /// <param name="context">The MongoDB context.</param>
        public MongoReadModelRepository(MongoContext context)
        {
            // NAMING CONVENTION:
            // Simple pluralization 's'. Ideally should use a proper pluralizer service for edge cases.
            _collection = context.GetCollection<TReadModel>($"{typeof(TReadModel).Name}s");
        }

        /// <summary>
        /// Inserts a new read model document into the collection.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        public async Task AddAsync(TReadModel entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        /// <summary>
        /// Removes a document from the collection by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the document to delete.</param>
        public async Task DeleteAsync(Guid id)
        {
            var filter = Builders<TReadModel>.Filter.Eq("_id", id);
            await _collection.DeleteOneAsync(filter);
        }

        /// <summary>
        /// Searches for documents matching a specific predicate.
        /// </summary>
        /// <param name="predicate">The filtering condition.</param>
        /// <returns>A collection of matching documents.</returns>
        public async Task<IEnumerable<TReadModel>> FindAsync(Expression<Func<TReadModel, bool>> predicate)
        {
            return await _collection.Find(predicate).ToListAsync();
        }

        /// <summary>
        /// Retrieves a paginated list of all documents in the collection.
        /// </summary>
        /// <param name="pageNumber">The 1-based page index.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A <see cref="PagedResult{T}"/> containing the data and pagination metadata.</returns>
        /// <performance>
        /// Uses <c>CountDocumentsAsync</c> which can be slow on large collections without appropriate indexes.
        /// </performance>
        public async Task<PagedResult<TReadModel>> GetAllPagedAsync(int pageNumber, int pageSize)
        {
            var count = await _collection.CountDocumentsAsync(FilterDefinition<TReadModel>.Empty);

            var items = await _collection.Find(FilterDefinition<TReadModel>.Empty)
                                         .Skip((pageNumber - 1) * pageSize)
                                         .Limit(pageSize)
                                         .ToListAsync();

            return new PagedResult<TReadModel>(items, (int)count, pageNumber, pageSize);
        }

        /// <summary>
        /// Retrieves a single document by its unique identifier.
        /// </summary>
        /// <param name="id">The UUID of the document.</param>
        /// <returns>The document if found; otherwise, null.</returns>
        public async Task<TReadModel?> GetByIdAsync(Guid id)
        {
            // MAPPING ASSUMPTION:
            // The MongoDB driver maps the C# property 'Id' or attribute '[BsonId]' to the '_id' field.
            var filter = Builders<TReadModel>.Filter.Eq("_id", id);
            return await _collection.Find(filter).SingleOrDefaultAsync();
        }

        /// <summary>
        /// Replaces an existing document with the provided entity state.
        /// </summary>
        /// <param name="entity">The updated entity instance.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the entity type does not have a readable 'Id' property or if the Id value is null.
        /// </exception>
        public async Task UpdateAsync(TReadModel entity)
        {
            // REFLECTION CAUTION:
            // Dynamic access to 'Id' property. This is a trade-off for generic flexibility
            // without enforcing a specific base class constraint for read models.
            var idProperty = typeof(TReadModel).GetProperty("Id");
            if (idProperty == null)
            {
                throw new InvalidOperationException("Entity must have an 'Id' property for update operations.");
            }

            var idValue = idProperty.GetValue(entity);
            if (idValue == null)
            {
                throw new InvalidOperationException("The 'Id' property of the entity cannot be null for an update operation.");
            }

            var id = (Guid)idValue;
            var filter = Builders<TReadModel>.Filter.Eq("_id", id);

            await _collection.ReplaceOneAsync(filter, entity);
        }
    }
}
