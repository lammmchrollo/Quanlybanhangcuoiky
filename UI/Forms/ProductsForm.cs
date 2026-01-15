using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL.Interfaces;
using Entity.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace UI.Forms
{
    public partial class ProductsForm : Form
    {
        private readonly IProductService _productService;

        public ProductsForm(IProductService productService)
        {
            InitializeComponent();
            _productService = productService;

            dgvProducts.AutoGenerateColumns = true;
        }

        private async void ProductsForm_Load(object sender, EventArgs e)
        {
            await LoadAllAsync();
        }

        private async Task LoadAllAsync()
        {
            try
            {
                var data = await _productService.GetAllAsync();
                dgvProducts.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnReload_Click(object sender, EventArgs e)
            => await LoadAllAsync();

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await _productService.SearchAsync(txtSearch.Text);
                dgvProducts.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnLowStock_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await _productService.GetLowStockAsync();
                dgvProducts.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private Product? GetSelected()
        {
            return dgvProducts.CurrentRow?.DataBoundItem as Product;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = GetSelected();
            if (selected == null) return;

            if (MessageBox.Show("Xóa hàng hóa này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _productService.DeleteAsync(selected.Id);
                await LoadAllAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Add/Edit: bước sau mình sẽ làm bằng 1 ProductEditForm
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var f = Program.ServiceProvider.GetRequiredService<ProductEditForm>();
            f.LoadForCreate();

            if (f.ShowDialog(this) == DialogResult.OK)
                await LoadAllAsync();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            var selected = GetSelected();
            if (selected == null) return;

            var f = Program.ServiceProvider.GetRequiredService<ProductEditForm>();
            await f.LoadForEditAsync(selected.Id);

            if (f.ShowDialog(this) == DialogResult.OK)
                await LoadAllAsync();
        }



    }
}
