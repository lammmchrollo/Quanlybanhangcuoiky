using System.Threading.Tasks;
using DAL.Context;
using DAL.Interfaces;
using Entity.Entities;

namespace DAL.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public UnitOfWork(AppDbContext db)
        {
            _db = db;

            Products = new GenericRepository<Product>(db);
            Suppliers = new GenericRepository<Supplier>(db);

            PurchaseReceipts = new GenericRepository<PurchaseReceipt>(db);
            PurchaseReceiptLines = new GenericRepository<PurchaseReceiptLine>(db);

            SalesInvoices = new GenericRepository<SalesInvoice>(db);
            SalesInvoiceLines = new GenericRepository<SalesInvoiceLine>(db);

            StockMovements = new GenericRepository<StockMovement>(db);

        }

        public AppDbContext Db => _db;

        public IGenericRepository<Product> Products { get; }
        public IGenericRepository<Supplier> Suppliers { get; }

        public IGenericRepository<PurchaseReceipt> PurchaseReceipts { get; }
        public IGenericRepository<PurchaseReceiptLine> PurchaseReceiptLines { get; }

        public IGenericRepository<SalesInvoice> SalesInvoices { get; }
        public IGenericRepository<SalesInvoiceLine> SalesInvoiceLines { get; }

        public IGenericRepository<StockMovement> StockMovements { get; }


        public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
