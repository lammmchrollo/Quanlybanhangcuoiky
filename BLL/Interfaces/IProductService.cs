using System.Collections.Generic;
using System.Threading.Tasks;
using Entity.Entities;

namespace BLL.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> SearchAsync(string keyword);
        Task<List<Product>> GetLowStockAsync();

        Task<Product?> GetByIdAsync(int id);
        Task<int> CreateAsync(Product p);
        Task UpdateAsync(Product p);
        Task DeleteAsync(int id);
    }
}
