using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BLL.Implementation
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _uow;

        public ReportService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<decimal> GetMonthlyTotalRevenueAsync(int year, int month)
        {
            var from = new DateTime(year, month, 1);
            var toExclusive = from.AddMonths(1);

            var total = await _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= from && l.SalesInvoice.CreatedAt < toExclusive)
                .SumAsync(l => (decimal)l.Quantity * l.UnitPrice);

            return total;
        }

        public async Task<List<DailyRevenueDto>> GetDailyRevenueOfMonthAsync(int year, int month)
        {
            var from = new DateTime(year, month, 1);
            var toExclusive = from.AddMonths(1);

            var query = _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= from && l.SalesInvoice.CreatedAt < toExclusive)
                .Select(l => new
                {
                    Date = l.SalesInvoice.CreatedAt.Date,
                    Revenue = (decimal)l.Quantity * l.UnitPrice,
                    Qty = l.Quantity
                });

            var result = await query
                .GroupBy(x => x.Date)
                .Select(g => new DailyRevenueDto
                {
                    Date = g.Key,
                    Revenue = g.Sum(x => x.Revenue),
                    TotalQuantity = g.Sum(x => x.Qty),
                    TotalLines = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return result;
        }


        private static (DateTime from, DateTime toExclusive) NormalizeRange(DateTime from, DateTime to)
        {
            var f = from.Date;
            var t = to.Date.AddDays(1);
            if (t <= f) throw new Exception("Khoảng ngày không hợp lệ.");
            return (f, t);
        }


        public async Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            // Doanh thu = sum(Quantity * UnitPrice) từ SalesInvoiceLines theo ngày tạo invoice
            var total = await _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= f && l.SalesInvoice.CreatedAt < t)
                .SumAsync(l => (decimal)l.Quantity * l.UnitPrice);

            return total;
        }

        public async Task<List<DailyRevenueDto>> GetDailyRevenueAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            var query = _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= f && l.SalesInvoice.CreatedAt < t)
                .Select(l => new
                {
                    Date = l.SalesInvoice.CreatedAt.Date,
                    Revenue = (decimal)l.Quantity * l.UnitPrice,
                    Qty = l.Quantity
                });

            var result = await query
                .GroupBy(x => x.Date)
                .Select(g => new DailyRevenueDto
                {
                    Date = g.Key,
                    Revenue = g.Sum(x => x.Revenue),
                    TotalQuantity = g.Sum(x => x.Qty),
                    TotalLines = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return result;
        }

        public async Task<List<TopProductDto>> GetTopProductsAsync(DateTime from, DateTime to, int top = 10)
        {
            var (f, t) = NormalizeRange(from, to);

            var result = await _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= f && l.SalesInvoice.CreatedAt < t)
                .GroupBy(l => new { l.ProductId, l.Product.Name })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => (decimal)x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .ThenByDescending(x => x.Revenue)
                .Take(top)
                .ToListAsync();

            return result;
        }

        public async Task<ReportSummaryDto> GetSummaryAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            var purchaseHeaders = _uow.Db.PurchaseReceipts
                .Where(x => x.CreatedAt >= f && x.CreatedAt < t);

            var purchaseLines = _uow.Db.PurchaseReceiptLines
                .Where(l => l.PurchaseReceipt.CreatedAt >= f && l.PurchaseReceipt.CreatedAt < t);

            var salesHeaders = _uow.Db.SalesInvoices
                .Where(x => x.CreatedAt >= f && x.CreatedAt < t);

            var salesLines = _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= f && l.SalesInvoice.CreatedAt < t);

            var dto = new ReportSummaryDto
            {
                From = f,
                To = to.Date,

                PurchaseCount = await purchaseHeaders.CountAsync(),
                PurchaseLineCount = await purchaseLines.CountAsync(),
                PurchaseTotalQty = await purchaseLines.SumAsync(x => x.Quantity),
                PurchaseTotalAmount = await purchaseLines.SumAsync(x => x.LineTotal),

                SalesCount = await salesHeaders.CountAsync(),
                SalesLineCount = await salesLines.CountAsync(),
                SalesTotalQty = await salesLines.SumAsync(x => x.Quantity),
                SalesTotalAmount = await salesLines.SumAsync(x => x.LineTotal),
            };

            dto.GrossProfit = dto.SalesTotalAmount - dto.PurchaseTotalAmount; // basic nhất
            return dto;
        }

        public async Task<List<PurchaseHeaderDto>> GetPurchaseHeadersAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            return await _uow.Db.PurchaseReceipts
                .Where(x => x.CreatedAt >= f && x.CreatedAt < t)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new PurchaseHeaderDto
                {
                    Id = x.Id,
                    ReceiptNo = x.ReceiptNo,
                    CreatedAt = x.CreatedAt,
                    TotalAmount = x.TotalAmount,
                    Note = x.Note
                })
                .ToListAsync();
        }

        public async Task<List<PurchaseLineDto>> GetPurchaseLinesAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            return await _uow.Db.PurchaseReceiptLines
                .Where(l => l.PurchaseReceipt.CreatedAt >= f && l.PurchaseReceipt.CreatedAt < t)
                .OrderByDescending(l => l.PurchaseReceipt.CreatedAt)
                .Select(l => new PurchaseLineDto
                {
                    ReceiptNo = l.PurchaseReceipt.ReceiptNo,
                    CreatedAt = l.PurchaseReceipt.CreatedAt,
                    ProductId = l.ProductId,
                    ProductCode = l.Product.Code,
                    ProductName = l.Product.Name,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    DiscountPercent = l.DiscountPercent,
                    LineTotal = l.LineTotal
                })
                .ToListAsync();
        }

        public async Task<List<SalesHeaderDto>> GetSalesHeadersAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            return await _uow.Db.SalesInvoices
                .Where(x => x.CreatedAt >= f && x.CreatedAt < t)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new SalesHeaderDto
                {
                    Id = x.Id,
                    InvoiceNo = x.InvoiceNo,
                    CreatedAt = x.CreatedAt,
                    TotalAmount = x.TotalAmount,
                    CustomerName = x.CustomerName
                })
                .ToListAsync();
        }

        public async Task<List<SalesLineDto>> GetSalesLinesAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            return await _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= f && l.SalesInvoice.CreatedAt < t)
                .OrderByDescending(l => l.SalesInvoice.CreatedAt)
                .Select(l => new SalesLineDto
                {
                    InvoiceNo = l.SalesInvoice.InvoiceNo,
                    CreatedAt = l.SalesInvoice.CreatedAt,
                    ProductId = l.ProductId,
                    ProductCode = l.Product.Code,
                    ProductName = l.Product.Name,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    DiscountPercent = l.DiscountPercent,
                    LineTotal = l.LineTotal
                })
                .ToListAsync();
        }

        public async Task<List<ProductInOutDto>> GetProductInOutAsync(DateTime from, DateTime to)
        {
            var (f, t) = NormalizeRange(from, to);

            var inQuery = _uow.Db.PurchaseReceiptLines
                .Where(l => l.PurchaseReceipt.CreatedAt >= f && l.PurchaseReceipt.CreatedAt < t)
                .GroupBy(l => new { l.ProductId, l.Product.Code, l.Product.Name })
                .Select(g => new
                {
                    g.Key.ProductId,
                    g.Key.Code,
                    g.Key.Name,
                    InQty = g.Sum(x => x.Quantity),
                    InAmount = g.Sum(x => x.LineTotal)
                });

            var outQuery = _uow.Db.SalesInvoiceLines
                .Where(l => l.SalesInvoice.CreatedAt >= f && l.SalesInvoice.CreatedAt < t)
                .GroupBy(l => new { l.ProductId, l.Product.Code, l.Product.Name })
                .Select(g => new
                {
                    g.Key.ProductId,
                    g.Key.Code,
                    g.Key.Name,
                    OutQty = g.Sum(x => x.Quantity),
                    OutAmount = g.Sum(x => x.LineTotal)
                });

            // join 2 phía, basic: full outer bằng cách union keys
            var ins = await inQuery.ToListAsync();
            var outs = await outQuery.ToListAsync();

            var dict = new Dictionary<int, ProductInOutDto>();

            foreach (var x in ins)
                dict[x.ProductId] = new ProductInOutDto
                {
                    ProductId = x.ProductId,
                    ProductCode = x.Code,
                    ProductName = x.Name,
                    InQty = x.InQty,
                    InAmount = x.InAmount
                };

            foreach (var x in outs)
            {
                if (!dict.TryGetValue(x.ProductId, out var dto))
                {
                    dto = new ProductInOutDto
                    {
                        ProductId = x.ProductId,
                        ProductCode = x.Code,
                        ProductName = x.Name
                    };
                    dict[x.ProductId] = dto;
                }

                dto.OutQty = x.OutQty;
                dto.OutAmount = x.OutAmount;
            }

            foreach (var dto in dict.Values)
                dto.GrossProfit = dto.OutAmount - dto.InAmount;

            return dict.Values
                .OrderByDescending(x => x.OutAmount)
                .ToList();
        }


    }
}
