using System.Threading.Tasks;
using Entity.Requests;

namespace BLL.Interfaces
{
    public interface IPurchaseService
    {
        Task<int> CreatePurchaseAsync(PurchaseCreateRequest request);
    }
}
