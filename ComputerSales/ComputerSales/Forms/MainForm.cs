using System;
using System.Windows.Forms;
using ComputerSales.Forms;
using ComputerSales.Reports;
using ComputerSales.Repositories;
using ComputerSales.Repositories.IRepositories;

namespace ComputerSales
{
    public partial class MainForm : Form
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IProductRepository _productRepository;
        private readonly ISaleRepository _saleRepository;
        private readonly ISaleProductRepository _saleProductRepository;
        private readonly ReportService _reportService;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(
            ICategoryRepository categoryRepository,
            IClientRepository clientRepository,
            IProductRepository productRepository,
            ISaleRepository saleRepository,
            ISaleProductRepository saleProductRepository,
            ReportService reportService) : this()
        {
            _categoryRepository = categoryRepository;
            _clientRepository = clientRepository;
            _productRepository = productRepository;
            _saleRepository = saleRepository;
            _saleProductRepository = saleProductRepository;
            _reportService = reportService;
        }

        private void  ‡ÚÂ„ÓËËToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new CategoriesForm(_categoryRepository);
            form.ShowDialog();
        }

        private void  ÎËÂÌÚ˚ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new ClientForm(_clientRepository);
            form.ShowDialog();
        }

        private void “Ó‚‡˚ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new ProductForms(_productRepository, _categoryRepository);
            form.ShowDialog();
        }

        private void œÓ‰‡ÊËToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new SalesForm(
                _saleRepository,
                _saleProductRepository,
                _clientRepository,
                _productRepository);
            form.ShowDialog();
        }

        private void ŒÚ˜ÂÚ˚ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_reportService == null)
            {
                MessageBox.Show("—Â‚ËÒ ÓÚ˜ÂÚÓ‚ ÌÂ ËÌËˆË‡ÎËÁËÓ‚‡Ì.", "Œ¯Ë·Í‡", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var form = new ReportsForm(_reportService);
            form.ShowDialog();
        }
    }
}