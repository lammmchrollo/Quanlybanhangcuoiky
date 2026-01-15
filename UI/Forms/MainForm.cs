using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace UI.Forms
{
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _sp;

        public MainForm(IServiceProvider sp)
        {
            InitializeComponent();
            _sp = sp;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            var f = _sp.GetRequiredService<ProductsForm>();
            f.ShowDialog(this);
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            var f = Program.ServiceProvider.GetRequiredService<PurchaseForm>();
            f.ShowDialog(this);
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            var f = Program.ServiceProvider.GetRequiredService<SalesForm>();
            f.ShowDialog(this);
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            var f = Program.ServiceProvider.GetRequiredService<ReportForm>();
            f.ShowDialog(this);
        }
    }
}
