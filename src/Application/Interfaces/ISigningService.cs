using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces
{
    public interface ISigningService
    {
        Task<bool> VerifySignatureAsync(string data, string signature);
    }
}
