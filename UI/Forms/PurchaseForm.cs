using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL.Interfaces;
using Entity.Requests;

namespace UI.Forms
{
    public partial class PurchaseForm : Form
    {
        private readonly IPurchaseService _purchaseService;
        private readonly IProductService _productService;
        private List<Entity.Entities.Product> _products = new();


        public PurchaseForm(IPurchaseService purchaseService, IProductService productService)
        {
            InitializeComponent();
            _purchaseService = purchaseService;
            _productService = productService;

            SetupGrid(); // sẽ viết lại ở dưới
        }


        private void SetupGrid()
        {
            dgvLines.AutoGenerateColumns = false;
            dgvLines.AllowUserToAddRows = false;
            dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLines.MultiSelect = false;

            dgvLines.Columns.Clear();

            // Combo column sẽ được build sau khi load _products
            dgvLines.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Số lượng",
                Name = "colQuantity",
                Width = 90
            });

            dgvLines.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn giá",
                Name = "colUnitPrice",
                Width = 120
            });

            dgvLines.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "CK (%)",
                Name = "colDiscount",
                Width = 70
            });

            dgvLines.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Thành tiền",
                Name = "colLineTotal",
                Width = 140,
                ReadOnly = true
            });

            // Sự kiện để tính tiền realtime
            dgvLines.CellValueChanged += dgvLines_CellValueChanged;
            dgvLines.CurrentCellDirtyStateChanged += dgvLines_CurrentCellDirtyStateChanged;
        }


        private void btnAddRow_Click(object sender, EventArgs e)
        {
            dgvLines.Rows.Add();
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvLines.CurrentRow != null)
                dgvLines.Rows.Remove(dgvLines.CurrentRow);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var req = new PurchaseCreateRequest
                {
                    ReceiptNo = txtReceiptNo.Text,
                    CreatedAt = dtpCreatedAt.Value,
                    SupplierId = null, // basic: chưa chọn NCC thì null
                    Note = null,
                    Lines = ReadLinesFromGrid()
                };

                var id = await _purchaseService.CreatePurchaseAsync(req);

                MessageBox.Show($"Lưu phiếu nhập thành công! ID = {id}");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<PurchaseLineRequest> ReadLinesFromGrid()
        {
            var lines = new List<PurchaseLineRequest>();

            foreach (DataGridViewRow row in dgvLines.Rows)
            {
                if (row.IsNewRow) continue;

                var pidObj = row.Cells["colProduct"].Value;
                if (pidObj == null) continue;

                int productId = ParseInt(pidObj);
                int qty = ParseInt(row.Cells["colQuantity"].Value);
                decimal price = ParseDecimal(row.Cells["colUnitPrice"].Value);
                decimal discount = ParseDecimal(row.Cells["colDiscount"].Value);

                if (productId <= 0) continue;
                if (qty <= 0) throw new Exception("Số lượng phải > 0");

                lines.Add(new PurchaseLineRequest
                {
                    ProductId = productId,
                    Quantity = qty,
                    UnitPrice = price,
                    DiscountPercent = discount
                });
            }

            return lines;
        }


        private async void PurchaseForm_Load(object sender, EventArgs e)
        {
            _productPicks = (await _productService.GetAllAsync())
                .Select(p => new ProductPick
                {
                    Id = p.Id,
                    Display = $"{p.Code} - {p.Name}",
                    PurchasePrice = p.PurchasePrice
                })
                .ToList();

            BuildProductComboColumn();
        }


        private void BuildProductComboColumn()
        {
            // nếu đã có thì xóa để tránh trùng
            if (dgvLines.Columns.Contains("colProduct"))
                dgvLines.Columns.Remove("colProduct");

            var colProduct = new DataGridViewComboBoxColumn
            {
                HeaderText = "Sản phẩm",
                Name = "colProduct",
                Width = 260,
                DataSource = _productPicks,
                DisplayMember = "Display",
                ValueMember = "Id",
                FlatStyle = FlatStyle.Flat
            };


            // chèn lên đầu
            dgvLines.Columns.Insert(0, colProduct);
        }



        private void dgvLines_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvLines.IsCurrentCellDirty)
                dgvLines.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvLines_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvLines.Rows[e.RowIndex].IsNewRow) return;

            var row = dgvLines.Rows[e.RowIndex];

            // Nếu vừa chọn sản phẩm -> auto fill UnitPrice mặc định
            if (dgvLines.Columns[e.ColumnIndex].Name == "colProduct")
            {
                var productIdObj = row.Cells["colProduct"].Value;
                if (productIdObj != null && int.TryParse(productIdObj.ToString(), out int pid))
                {
                    var pick = _productPicks.FirstOrDefault(x => x.Id == pid);
                    if (pick != null)
                    {
                        // nếu chưa nhập giá thì auto fill
                        if (row.Cells["colUnitPrice"].Value == null || string.IsNullOrWhiteSpace(row.Cells["colUnitPrice"].Value.ToString()))
                            row.Cells["colUnitPrice"].Value = pick.PurchasePrice;
                    }
                }
            }

            RecalcRow(row);
            RecalcTotal();
        }

        private void RecalcRow(DataGridViewRow row)
        {
            int qty = ParseInt(row.Cells["colQuantity"].Value);
            decimal price = ParseDecimal(row.Cells["colUnitPrice"].Value);
            decimal discount = ParseDecimal(row.Cells["colDiscount"].Value);

            if (discount < 0) discount = 0;
            if (discount > 100) discount = 100;

            decimal lineTotal = qty * price * (1 - discount / 100m);
            row.Cells["colLineTotal"].Value = lineTotal;
        }

        private void RecalcTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow r in dgvLines.Rows)
            {
                if (r.IsNewRow) continue;
                total += ParseDecimal(r.Cells["colLineTotal"].Value);
            }

            lblTotalAmount.Text = $"Tổng tiền: {total:n0}";
        }


        private static int ParseInt(object? val)
        {
            if (val == null) return 0;
            return int.TryParse(val.ToString(), out var x) ? x : 0;
        }

        private static decimal ParseDecimal(object? val)
        {
            if (val == null) return 0m;
            return decimal.TryParse(val.ToString(), out var x) ? x : 0m;
        }


        private class ProductPick
        {
            public int Id { get; set; }
            public string Display { get; set; } = "";
            public decimal PurchasePrice { get; set; }
        }

        private List<ProductPick> _productPicks = new();

    }

}
