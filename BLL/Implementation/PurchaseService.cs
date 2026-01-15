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
    public class PurchaseService : IPurchaseService
    {
        private readonly IUnitOfWork _uow;

        public PurchaseService(IUnitOfWork uow)
        {
            _uow = uow;
        }



        public async Task<int> CreatePurchaseAsync(PurchaseCreateRequest request)
        {
            Validate(request);

            await using var tx = await _uow.Db.Database.BeginTransactionAsync();
            try
            {
                // 1) Tạo master phiếu nhập
                var receipt = new PurchaseReceipt
                {
                    ReceiptNo = request.ReceiptNo.Trim(),
                    CreatedAt = request.CreatedAt,
                    SupplierId = request.SupplierId,
                    Note = request.Note,
                    TotalAmount = 0 // sẽ tính sau
                };

                await _uow.PurchaseReceipts.AddAsync(receipt);
                await _uow.SaveChangesAsync(); // để có receipt.Id

                // 2) Tạo detail + 3) cập nhật tồn + 4) ghi stock movement
                decimal total = 0;

                foreach (var line in request.Lines)
                {
                    var product = await _uow.Db.Products
                        .FirstOrDefaultAsync(p => p.Id == line.ProductId);

                    if (product == null)
                        throw new Exception($"Không tìm thấy ProductId = {line.ProductId}");

                    // Validate discount
                    if (line.DiscountPercent < 0 || line.DiscountPercent > 100)
                        throw new Exception("Chiết khấu (%) phải trong khoảng 0..100");

                    // Tính thành tiền dòng: Qty * UnitPrice * (1 - discount%)
                    decimal lineTotal = line.Quantity * line.UnitPrice * (1 - line.DiscountPercent / 100m);
                    total += lineTotal;

                    // Lưu chi tiết phiếu nhập
                    var detail = new PurchaseReceiptLine
                    {
                        PurchaseReceiptId = receipt.Id,
                        ProductId = line.ProductId,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,

                        DiscountPercent = line.DiscountPercent,
                        LineTotal = lineTotal
                    };
                    await _uow.PurchaseReceiptLines.AddAsync(detail);

                    // Tăng tồn kho
                    product.StockQuantity += line.Quantity;

                    // (Tuỳ chọn) cập nhật giá nhập gần nhất
                    if (line.UnitPrice >= 0)
                        product.PurchasePrice = line.UnitPrice;

                    // Ghi lịch sử nhập kho
                    var mv = new StockMovement
                    {
                        CreatedAt = receipt.CreatedAt,
                        ProductId = line.ProductId,
                        QuantityChange = +line.Quantity,
                        MovementType = "IN",
                        RefNo = receipt.ReceiptNo,
                        Note = "Nhập hàng"
                    };
                    await _uow.StockMovements.AddAsync(mv);
                }

                // Cập nhật tổng tiền cho master
                receipt.TotalAmount = total;
                _uow.PurchaseReceipts.Update(receipt);

                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return receipt.Id;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
        private static void Validate(PurchaseCreateRequest request)
        {
            if (request == null) throw new Exception("Dữ liệu không hợp lệ.");
            if (string.IsNullOrWhiteSpace(request.ReceiptNo))
                throw new Exception("Mã phiếu nhập không được trống.");

            if (request.Lines == null || request.Lines.Count == 0)
                throw new Exception("Phiếu nhập phải có ít nhất 1 dòng hàng.");

            var duplicateProduct = request.Lines
                .GroupBy(x => x.ProductId)
                .Any(g => g.Count() > 1);
            if (duplicateProduct)
                throw new Exception("Trong phiếu nhập có sản phẩm bị trùng. Hãy gộp số lượng.");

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
