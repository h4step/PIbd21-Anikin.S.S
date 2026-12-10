using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ComputerSales.Reports;

namespace ComputerSales.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly ReportService _reportService = null!;

        private sealed class FilterItem
        {
            public int? Id { get; init; }
            public string Name { get; init; } = string.Empty;
            public override string ToString() => Name;
        }

        public ReportsForm()
        {
            InitializeComponent();
        }

        public ReportsForm(ReportService reportService) : this()
        {
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
            dtpPdfDate.Value = DateTime.Today;

            LoadProductFilter();
        }

        private void LoadProductFilter()
        {
            var items = new List<FilterItem>
            {
                new FilterItem { Id = null, Name = "— Все товары —" }
            };

            foreach (var product in _reportService.GetProductsForFilter())
            {
                items.Add(new FilterItem { Id = product.Id, Name = product.Name });
            }

            cmbExcelProduct.DataSource = items;
            cmbExcelProduct.DisplayMember = nameof(FilterItem.Name);
            cmbExcelProduct.ValueMember = nameof(FilterItem.Id);
            cmbExcelProduct.SelectedIndex = 0;
        }

        private void btnExportWord_Click(object sender, EventArgs e)
        {
            if (!chkCategories.Checked && !chkClients.Checked && !chkProducts.Checked)
            {
                MessageBox.Show("Выберите хотя бы один справочник.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Документ Word (*.docx)|*.docx",
                FileName = $"Справочники_{DateTime.Now:yyyyMMdd}.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _reportService.GenerateDirectoriesWordReport(
                    sfd.FileName,
                    chkCategories.Checked,
                    chkClients.Checked,
                    chkProducts.Checked);

                MessageBox.Show("Отчет Word успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании Word-отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Дата начала не может быть больше даты окончания.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Таблица Excel (*.xlsx)|*.xlsx",
                FileName = $"Операции_{dtpFrom.Value:yyyyMMdd}_{dtpTo.Value:yyyyMMdd}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                int? selectedProductId = (cmbExcelProduct.SelectedItem as FilterItem)?.Id;

                _reportService.GenerateOperationsExcelReport(
                    sfd.FileName,
                    dtpFrom.Value,
                    dtpTo.Value,
                    selectedProductId);

                MessageBox.Show("Отчет Excel успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании Excel-отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Документ PDF (*.pdf)|*.pdf",
                FileName = $"Диаграмма_продаж_{dtpPdfDate.Value:yyyyMMdd}.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _reportService.GenerateSalesPiePdfReport(sfd.FileName, dtpPdfDate.Value);
                MessageBox.Show("Отчет PDF с диаграммой успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании PDF-отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}