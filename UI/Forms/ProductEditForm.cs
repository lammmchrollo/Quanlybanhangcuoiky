using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL.Interfaces;
using Entity.Entities;

namespace UI.Forms
{
    public partial class ProductEditForm : Form
    {
        private readonly IProductService _productService;
        private int? _editingId;

        public ProductEditForm(IProductService productService)
        {
            InitializeComponent();
            _productService = productService;
        }

        // =========================
        // THÊM MỚI
        // =========================
        public void LoadForCreate()
        {
            _editingId = null;

            txtCode.Text = "";
            txtName.Text = "";
            txtUnit.Text = "";

            nudPurchasePrice.Value = 0;
            nudSalePrice.Value = 0;
            nudStock.Value = 0;
            nudReorder.Value = 0;

            Text = "Thêm hàng hóa";
        }

        // =========================
        // SỬA
        // =========================
        public async Task LoadForEditAsync(int productId)
        {
            _editingId = productId;

            var p = await _productService.GetByIdAsync(productId);
            if (p == null)
            {
                MessageBox.Show("Không tìm thấy hàng hóa.");
                Close();
                return;
            }

            txtCode.Text = p.Code;
            txtName.Text = p.Name;
            txtUnit.Text = p.Unit;

            nudPurchasePrice.Value = p.PurchasePrice;
            nudSalePrice.Value = p.SalePrice;
            nudStock.Value = p.StockQuantity;
            nudReorder.Value = p.ReorderLevel;

            Text = "Sửa hàng hóa";
        }

        // =========================
        // SAVE
        // =========================
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var product = new Product
                {
                    Id = _editingId ?? 0,
                    Code = txtCode.Text,
                    Name = txtName.Text,
                    Unit = txtUnit.Text,
                    PurchasePrice = nudPurchasePrice.Value,
                    SalePrice = nudSalePrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    ReorderLevel = (int)nudReorder.Value,
                    IsActive = true
                };

                if (_editingId.HasValue)
                    await _productService.UpdateAsync(product);
                else
                    await _productService.CreateAsync(product);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================
        // CANCEL
        // =========================
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
