using System.Threading.Tasks;
using DAL.Context;
using Entity.Entities;

namespace DAL.Interfaces
{
    public interface IUnitOfWork
    {
        AppDbContext Db { get; }

        IGenericRepository<Product> Products { get; }
        IGenericRepository<Supplier> Suppliers { get; }

        IGenericRepository<PurchaseReceipt> PurchaseReceipts { get; }
        IGenericRepository<PurchaseReceiptLine> PurchaseReceiptLines { get; }

        IGenericRepository<SalesInvoice> SalesInvoices { get; }
        IGenericRepository<SalesInvoiceLine> SalesInvoiceLines { get; }

        IGenericRepository<StockMovement> StockMovements { get; }


        Task<int> SaveChangesAsync();
    }
}
