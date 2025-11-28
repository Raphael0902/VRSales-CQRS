using System.Collections.Generic;
using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces
{
    public interface IScriptExecutionService
    {
        Task<object> ExecuteScriptAsync(string scriptContent, Dictionary<string, object> context);
    }
}
