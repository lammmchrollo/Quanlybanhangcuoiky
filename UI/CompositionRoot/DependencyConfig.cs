using System.Configuration;
using DAL.Context;
using DAL.Implementations;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BLL.Interfaces;
using BLL.Implementation;
using UI.Forms;

namespace UI.CompositionRoot
{
    public static class DependencyConfig
    {
        public static ServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();

            var connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connStr));

            // DAL
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ISalesService, SalesService>();
            services.AddTransient<SalesForm>();

            // BLL
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<BLL.Interfaces.IPurchaseService, BLL.Implementation.PurchaseService>();
            services.AddTransient<UI.Forms.PurchaseForm>();

            services.AddScoped<BLL.Interfaces.IAuthService, BLL.Implementation.AuthService>();
            services.AddTransient<UI.Forms.LoginForm>();



            // Forms
            services.AddTransient<MainForm>();
            services.AddTransient<ProductsForm>();
            services.AddTransient<ProductEditForm>();
            services.AddTransient<PurchaseForm>();
            services.AddScoped<BLL.Interfaces.ISalesService, BLL.Implementation.SalesService>();
            services.AddTransient<UI.Forms.SalesForm>();
            services.AddScoped<BLL.Interfaces.IReportService, BLL.Implementation.ReportService>();
            services.AddTransient<UI.Forms.ReportForm>();

            services.AddScoped<IProductService, ProductService>();
            services.AddTransient<PurchaseForm>();



            return services.BuildServiceProvider();
        }
    }
}
