using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BLL.Interfaces;
using Entity.Requests;

namespace UI.Forms
{
    public partial class SalesForm : Form
    {
        private readonly ISalesService _salesService;
        private readonly IProductService _productService;

        private List<ProductPick> _productPicks = new();

        private class ProductPick
        {
            public int Id { get; set; }
            public string Display { get; set; } = "";
            public decimal DefaultPrice { get; set; }   // ở Sales = SalePrice
        }

        public SalesForm(ISalesService salesService, IProductService productService)
        {
            InitializeComponent();
            _salesService = salesService;
            _productService = productService;

            SetupGrid();

            dtpCreatedAt.Value = DateTime.Now;
        }

        private void SetupGrid()
        {
            dgvLines.AutoGenerateColumns = false;
            dgvLines.AllowUserToAddRows = false;
            dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLines.MultiSelect = false;

            dgvLines.Columns.Clear();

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

            dgvLines.CellValueChanged += dgvLines_CellValueChanged;
            dgvLines.CurrentCellDirtyStateChanged += dgvLines_CurrentCellDirtyStateChanged;
            dgvLines.DataError += dgvLines_DataError; // tránh lỗi combo
        }


        private void BuildProductComboColumn()
        {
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
            var row = dgvLines.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            if (dgvLines.Columns[e.ColumnIndex].Name == "colProduct")
            {
                var pidObj = row.Cells["colProduct"].Value;
                int pid = ParseInt(pidObj);

                var pick = _productPicks.FirstOrDefault(x => x.Id == pid);
                if (pick != null)
                {
                    // Auto fill đơn giá bán nếu chưa nhập
                    var unitCell = row.Cells["colUnitPrice"].Value?.ToString();
                    if (string.IsNullOrWhiteSpace(unitCell))
                        row.Cells["colUnitPrice"].Value = pick.DefaultPrice;
                }
            }

            RecalcRow(row);
            RecalcTotal();
        }

        private void dgvLines_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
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



        private void btnAddRow_Click(object sender, EventArgs e)
        {
            dgvLines.Rows.Add();
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvLines.CurrentRow != null && !dgvLines.CurrentRow.IsNewRow)
                dgvLines.Rows.Remove(dgvLines.CurrentRow);

            RecalcTotal();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var req = new SalesCreateRequest
                {
                    InvoiceNo = txtInvoiceNo.Text,
                    CreatedAt = dtpCreatedAt.Value,
                    CustomerName = "", // Option 1: chưa làm textbox khách
                    Lines = ReadLinesFromGrid()
                };

                var id = await _salesService.CreateSaleAsync(req);

                MessageBox.Show($"Lưu hóa đơn thành công! ID = {id}", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private List<SalesLineRequest> ReadLinesFromGrid()
        {
            var lines = new List<SalesLineRequest>();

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

                lines.Add(new SalesLineRequest
                {
                    ProductId = productId,
                    Quantity = qty,
                    UnitPrice = price,
                    DiscountPercent = discount
                });
            }

            return lines;
        }


        private async void SalesForm_Load(object sender, EventArgs e)
        {
            var products = await _productService.GetAllAsync();
            _productPicks = products.Select(p => new ProductPick
            {
                Id = p.Id,
                Display = $"{p.Code} - {p.Name}",
                DefaultPrice = p.SalePrice
            }).ToList();

            BuildProductComboColumn();
        }


        
    }
}
