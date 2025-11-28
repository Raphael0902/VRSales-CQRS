using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces
{
    public interface IDomainHookService
    {
        Task<object> TriggerHookAsync(string hookName, object context);
    }
}
