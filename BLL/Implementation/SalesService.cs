using System;
using System.Linq;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity.Entities;
using Entity.Requests;
using Microsoft.EntityFrameworkCore;

namespace BLL.Implementation
{
    public class SalesService : ISalesService
    {
        private readonly IUnitOfWork _uow;

        public SalesService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> CreateSaleAsync(SalesCreateRequest request)
        {
            Validate(request);

            await using var tx = await _uow.Db.Database.BeginTransactionAsync();
            try
            {
                // 1) Master hóa đơn
                var invoice = new SalesInvoice
                {
                    InvoiceNo = request.InvoiceNo.Trim(),
                    CreatedAt = request.CreatedAt,
                    CustomerName = request.CustomerName?.Trim() ?? "",
                    TotalAmount = 0 // tính sau
                };

                await _uow.SalesInvoices.AddAsync(invoice);
                await _uow.SaveChangesAsync(); // lấy invoice.Id

                decimal total = 0;

                // 2) Detail + 3) trừ tồn + 4) movement
                foreach (var line in request.Lines)
                {
                    var product = await _uow.Db.Products
                        .FirstOrDefaultAsync(p => p.Id == line.ProductId);

                    if (product == null)
                        throw new Exception($"Không tìm thấy ProductId = {line.ProductId}");

                    if (line.DiscountPercent < 0 || line.DiscountPercent > 100)
                        throw new Exception("Chiết khấu (%) phải trong khoảng 0..100");

                    // Kiểm tra tồn kho
                    if (product.StockQuantity < line.Quantity)
                        throw new Exception($"Không đủ tồn kho cho sản phẩm: {product.Name}");

                    decimal lineTotal = line.Quantity * line.UnitPrice * (1 - line.DiscountPercent / 100m);
                    total += lineTotal;

                    var detail = new SalesInvoiceLine
                    {
                        SalesInvoiceId = invoice.Id,
                        ProductId = line.ProductId,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,

                        DiscountPercent = line.DiscountPercent,
                        LineTotal = lineTotal
                    };

                    await _uow.SalesInvoiceLines.AddAsync(detail);

                    // Trừ tồn kho
                    product.StockQuantity -= line.Quantity;

                    // Ghi lịch sử xuất kho
                    var mv = new StockMovement
                    {
                        CreatedAt = invoice.CreatedAt,
                        ProductId = line.ProductId,
                        QuantityChange = -line.Quantity,
                        MovementType = "OUT",
                        RefNo = invoice.InvoiceNo,
                        Note = "Bán hàng"
                    };
                    await _uow.StockMovements.AddAsync(mv);
                }

                // set tổng tiền cho master
                invoice.TotalAmount = total;
                _uow.SalesInvoices.Update(invoice);

                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return invoice.Id;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }




        private static void Validate(SalesCreateRequest request)
        {
            if (request == null) throw new Exception("Dữ liệu không hợp lệ.");
            if (string.IsNullOrWhiteSpace(request.InvoiceNo))
                throw new Exception("Mã hóa đơn không được trống.");

            if (request.Lines == null || request.Lines.Count == 0)
                throw new Exception("Hóa đơn phải có ít nhất 1 dòng hàng.");

            var duplicateProduct = request.Lines
                .GroupBy(x => x.ProductId)
                .Any(g => g.Count() > 1);
            if (duplicateProduct)
                throw new Exception("Sản phẩm bị trùng trong hóa đơn. Hãy gộp số lượng.");

            foreach (var line in request.Lines)
            {
                if (line.ProductId <= 0) throw new Exception("Sản phẩm không hợp lệ.");
                if (line.Quantity <= 0) throw new Exception("Số lượng phải > 0.");
                if (line.UnitPrice < 0) throw new Exception("Đơn giá không hợp lệ.");
                if (line.DiscountPercent < 0 || line.DiscountPercent > 100)
                    throw new Exception("Chiết khấu (%) phải trong khoảng 0..100.");
            }
        }

    }
}
