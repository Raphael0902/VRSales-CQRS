using System.Threading.Tasks;

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Interfaces
{
    public interface IJitProvisioningService
    {
        Task<string> StoreProvisioningInfoAsync(JitProvisioningInfo info);
        Task<JitProvisioningInfo?> RetrieveProvisioningInfoAsync(string key);
    }
}
