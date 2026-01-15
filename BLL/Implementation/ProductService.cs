using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity.Entities;

namespace BLL.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;

        public ProductService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<List<Product>> GetAllAsync()
            => _uow.Products.GetAllAsync();

        public async Task<List<Product>> SearchAsync(string keyword)
        {
            keyword = (keyword ?? "").Trim();
            if (keyword.Length == 0) return await GetAllAsync();

            return await _uow.Products.FindAsync(p =>
                p.Code.Contains(keyword) || p.Name.Contains(keyword));
        }

        public Task<List<Product>> GetLowStockAsync()
            => _uow.Products.FindAsync(p => p.IsActive && p.StockQuantity <= p.ReorderLevel);

        public Task<Product?> GetByIdAsync(int id)
            => _uow.Products.GetByIdAsync(id);

        public async Task<int> CreateAsync(Product p)
        {
            Validate(p);

            // Code/Name basic normalize
            p.Code = p.Code.Trim();
            p.Name = p.Name.Trim();

            await _uow.Products.AddAsync(p);
            await _uow.SaveChangesAsync();
            return p.Id;
        }

        public async Task UpdateAsync(Product p)
        {
            Validate(p);

            var exist = await _uow.Products.GetByIdAsync(p.Id);
            if (exist == null) throw new Exception("Không tìm thấy hàng hóa.");

            exist.Code = p.Code.Trim();
            exist.Name = p.Name.Trim();
            exist.Unit = p.Unit?.Trim() ?? "";
            exist.PurchasePrice = p.PurchasePrice;
            exist.SalePrice = p.SalePrice;
            exist.StockQuantity = p.StockQuantity;
            exist.ReorderLevel = p.ReorderLevel;
            exist.SupplierId = p.SupplierId;
            exist.IsActive = p.IsActive;

            _uow.Products.Update(exist);
            await _uow.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var exist = await _uow.Products.GetByIdAsync(id);
            if (exist == null) return;

            _uow.Products.Remove(exist);
            await _uow.SaveChangesAsync();
        }

        private static void Validate(Product p)
        {
            if (p == null) throw new Exception("Dữ liệu không hợp lệ.");
            if (string.IsNullOrWhiteSpace(p.Code)) throw new Exception("Mã hàng hóa không được trống.");
            if (string.IsNullOrWhiteSpace(p.Name)) throw new Exception("Tên hàng hóa không được trống.");
            if (p.PurchasePrice < 0) throw new Exception("Giá nhập không hợp lệ.");
            if (p.SalePrice < 0) throw new Exception("Giá bán không hợp lệ.");
            if (p.StockQuantity < 0) throw new Exception("Tồn kho không hợp lệ.");
            if (p.ReorderLevel < 0) throw new Exception("Ngưỡng cảnh báo không hợp lệ.");
        }
    }
}
