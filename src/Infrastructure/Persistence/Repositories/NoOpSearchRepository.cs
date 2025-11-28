using System.Threading.Tasks;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Persistence.Repositories
{
    public class NoOpSearchRepository<T> : ISearchRepository<T> where T : class
    {
        public Task<PagedResult<T>> SearchAsync(string query, int page, int pageSize)
        {
            return Task.FromResult(new PagedResult<T>(new System.Collections.Generic.List<T>(), 0, page, pageSize));
        }

        public Task IndexAsync(T document)
        {
            return Task.CompletedTask;
        }

        public Task DeleteAsync(string id)
        {
            return Task.CompletedTask;
        }
    }
}
