using System.Threading.Tasks;
using Entity.Requests;

namespace BLL.Interfaces
{
    public interface ISalesService
    {
        Task<int> CreateSaleAsync(SalesCreateRequest request);
    }
}
