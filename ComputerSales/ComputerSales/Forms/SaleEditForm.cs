using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using ComputerSales.Models;

namespace ComputerSales.Forms
{
    public partial class SaleEditForm : Form
    {
        public class SaleDraftItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int Count { get; set; }
            public decimal PriceAtSale { get; set; }
            public decimal LineTotal => Count * PriceAtSale;
        }

        private readonly BindingList<SaleDraftItem> _items = new BindingList<SaleDraftItem>();

        public int SelectedClientId => cmbClient.SelectedValue is int id ? id : 0;

        public DateTime SaleDate
        {
            get
            {
                var dt = dtpSaleDate.Value;
                if (dt.Kind == DateTimeKind.Utc)
                    return dt;

                var kind = dt.Kind == DateTimeKind.Unspecified ? DateTimeKind.Local : dt.Kind;
                return DateTime.SpecifyKind(dt, kind).ToUniversalTime();
            }
        }

        public decimal TotalAmount => _items.Sum(i => i.LineTotal);
        public IReadOnlyList<SaleDraftItem> SelectedItems => _items.ToList();

        public SaleEditForm()
        {
            InitializeComponent();
        }

        public SaleEditForm(List<Client> clients, List<Product> products) : this()
        {
            Text = "Новая продажа";

            cmbClient.DataSource = clients ?? new List<Client>();
            cmbClient.DisplayMember = nameof(Client.FullName);
            cmbClient.ValueMember = nameof(Client.Id);

            cmbProduct.DataSource = products ?? new List<Product>();
            cmbProduct.DisplayMember = nameof(Product.Name);
            cmbProduct.ValueMember = nameof(Product.Id);

            numCount.Minimum = 1;
            numCount.Maximum = 100000;
            numCount.Value = 1;

            dataGridViewItems.DataSource = _items;
            ConfigureItemsGrid();
            UpdateTotalLabel();
        }

        private void ConfigureItemsGrid()
        {
            if (dataGridViewItems.Columns[nameof(SaleDraftItem.ProductId)] != null)
                dataGridViewItems.Columns[nameof(SaleDraftItem.ProductId)].Visible = false;
            if (dataGridViewItems.Columns[nameof(SaleDraftItem.ProductName)] != null)
                dataGridViewItems.Columns[nameof(SaleDraftItem.ProductName)].HeaderText = "Товар";
            if (dataGridViewItems.Columns[nameof(SaleDraftItem.Count)] != null)
                dataGridViewItems.Columns[nameof(SaleDraftItem.Count)].HeaderText = "Кол-во";
            if (dataGridViewItems.Columns[nameof(SaleDraftItem.PriceAtSale)] != null)
                dataGridViewItems.Columns[nameof(SaleDraftItem.PriceAtSale)].HeaderText = "Цена";
            if (dataGridViewItems.Columns[nameof(SaleDraftItem.LineTotal)] != null)
                dataGridViewItems.Columns[nameof(SaleDraftItem.LineTotal)].HeaderText = "Сумма";
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is not Product selectedProduct)
                return;

            int count = (int)numCount.Value;
            if (count <= 0)
            {
                MessageBox.Show("Количество должно быть больше нуля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var existing = _items.FirstOrDefault(i => i.ProductId == selectedProduct.Id);
            if (existing != null)
            {
                existing.Count += count;
                _items.ResetBindings();
            }
            else
            {
                _items.Add(new SaleDraftItem
                {
                    ProductId = selectedProduct.Id,
                    ProductName = selectedProduct.Name,
                    Count = count,
                    PriceAtSale = selectedProduct.Price
                });
            }

            UpdateTotalLabel();
        }

        private void UpdateTotalLabel()
        {
            lblTotalAmount.Text = $"Итого: {TotalAmount:N2}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SelectedClientId <= 0)
            {
                MessageBox.Show("Выберите клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_items.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в продажу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}