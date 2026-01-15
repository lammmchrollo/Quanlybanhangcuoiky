using Entity.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BLL.Interfaces
{
    public interface IReportService
    {
        Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to);
        Task<List<DailyRevenueDto>> GetDailyRevenueAsync(DateTime from, DateTime to);

        Task<List<TopProductDto>> GetTopProductsAsync(DateTime from, DateTime to, int top = 10);

        Task<decimal> GetMonthlyTotalRevenueAsync(int year, int month);
        Task<List<Entity.DTOs.DailyRevenueDto>> GetDailyRevenueOfMonthAsync(int year, int month);

        Task<ReportSummaryDto> GetSummaryAsync(DateTime from, DateTime to);

        Task<List<PurchaseHeaderDto>> GetPurchaseHeadersAsync(DateTime from, DateTime to);
        Task<List<PurchaseLineDto>> GetPurchaseLinesAsync(DateTime from, DateTime to);

        Task<List<SalesHeaderDto>> GetSalesHeadersAsync(DateTime from, DateTime to);
        Task<List<SalesLineDto>> GetSalesLinesAsync(DateTime from, DateTime to);

        Task<List<ProductInOutDto>> GetProductInOutAsync(DateTime from, DateTime to);
    }
}
