using System;
using System.Collections.Generic;
using System.Linq;
using ComputerSales.Builders;
using ComputerSales.Models;
using ComputerSales.Repositories;
using ComputerSales.Repositories.IRepositories;
using Microsoft.Extensions.Logging;

namespace ComputerSales.Reports
{
    public class ReportService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IProductRepository _productRepository;
        private readonly ISaleRepository _saleRepository;
        private readonly ISaleProductRepository _saleProductRepository;
        private readonly ILogger<ReportService> _logger;

        public ReportService(
            ICategoryRepository categoryRepository,
            IClientRepository clientRepository,
            IProductRepository productRepository,
            ISaleRepository saleRepository,
            ISaleProductRepository saleProductRepository,
            ILogger<ReportService> logger)
        {
            _categoryRepository = categoryRepository;
            _clientRepository = clientRepository;
            _productRepository = productRepository;
            _saleRepository = saleRepository;
            _saleProductRepository = saleProductRepository;
            _logger = logger;
        }

        public List<Product> GetProductsForFilter()
        {
            return _productRepository.GetAll().OrderBy(p => p.Name).ToList();
        }

        public void GenerateDirectoriesWordReport(
            string filePath,
            bool includeCategories,
            bool includeClients,
            bool includeProducts)
        {
            _logger.LogInformation(
                "Запуск Отчета 1 (Word). Файл: {FilePath}, Категории: {Cat}, Клиенты: {Cli}, Товары: {Prod}",
                filePath, includeCategories, includeClients, includeProducts);

            try
            {
                var builder = new WordBuilder()
                    .AddHeader("Отчет по справочникам системы «ComputerSales»")
                    .AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

                if (includeCategories)
                {
                    var categories = _categoryRepository.GetAll().ToList();
                    var rows = new List<string[]> { new[] { "ID", "Название", "Описание" } };
                    rows.AddRange(categories.Select(c => new[]
                    {
                        c.Id.ToString(),
                        c.Name,
                        c.Description
                    }));

                    builder.AddHeader("Справочник: Категории")
                           .AddTable(rows, new[] { 1000, 3500, 5000 });
                }

                if (includeClients)
                {
                    var clients = _clientRepository.GetAll().ToList();
                    var rows = new List<string[]> { new[] { "ID", "ФИО клиента", "Телефон" } };
                    rows.AddRange(clients.Select(c => new[]
                    {
                        c.Id.ToString(),
                        c.FullName,
                        c.Phone
                    }));

                    builder.AddHeader("Справочник: Клиенты")
                           .AddTable(rows, new[] { 1000, 5000, 3500 });
                }

                if (includeProducts)
                {
                    var products = _productRepository.GetAll().ToList();
                    var rows = new List<string[]> { new[] { "ID", "Наименование", "Цена", "Себестоимость", "Характеристики" } };
                    rows.AddRange(products.Select(p => new[]
                    {
                        p.Id.ToString(),
                        p.Name,
                        p.Price.ToString("N2"),
                        p.CostPrice.ToString("N2"),
                        p.Features.ToString()
                    }));

                    builder.AddHeader("Справочник: Товары")
                           .AddTable(rows, new[] { 800, 3200, 1500, 1500, 2500 });
                }

                builder.Build(filePath);
                _logger.LogInformation("Отчет 1 (Word) успешно сохранен: {FilePath}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Отчета 1 (Word)");
                throw;
            }
        }

        // ОТЧЕТ 2: История продаж товаров по клиентам и чекам за период в Excel (.xlsx)
        public void GenerateOperationsExcelReport(string filePath, DateTime dateFrom, DateTime dateTo, int? productId = null)
        {
            _logger.LogInformation(
                "Запуск Отчета 2 (Excel). Файл: {FilePath}, Период: {From:dd.MM.yyyy} - {To:dd.MM.yyyy}, ProductId: {ProductId}",
                filePath, dateFrom, dateTo, productId?.ToString() ?? "Все");

            try
            {
                var start = dateFrom.Date;
                var end = dateTo.Date.AddDays(1).AddTicks(-1);

                var productsById = _productRepository.GetAll().ToDictionary(p => p.Id, p => p);
                var clientsById = _clientRepository.GetAll().ToDictionary(c => c.Id, c => c.FullName);

                var salesById = _saleRepository.GetAll()
                    .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                    .ToDictionary(s => s.Id, s => s);

                var saleProductsQuery = _saleProductRepository.GetAll()
                    .Where(sp => salesById.ContainsKey(sp.SaleId) && productsById.ContainsKey(sp.ProductId));

                if (productId.HasValue)
                {
                    saleProductsQuery = saleProductsQuery.Where(sp => sp.ProductId == productId.Value);
                }

                var reportRows = saleProductsQuery
                    .Select(sp =>
                    {
                        var sale = salesById[sp.SaleId];
                        var product = productsById[sp.ProductId];
                        var clientName = clientsById.TryGetValue(sale.ClientId, out var name)
                            ? name
                            : $"Клиент #{sale.ClientId}";

                        var sum = sp.Count * sp.PriceAtSale;
                        var profit = sp.Count * (sp.PriceAtSale - product.CostPrice);

                        return new
                        {
                            SaleId = sale.Id,
                            SaleDate = sale.SaleDate,
                            ClientName = clientName,
                            ProductName = product.Name,
                            Count = sp.Count,
                            PriceAtSale = sp.PriceAtSale,
                            Sum = sum,
                            Profit = profit
                        };
                    })
                    .OrderBy(r => r.SaleDate)
                    .ThenBy(r => r.SaleId)
                    .ToList();

                string filterLabel = productId.HasValue && productsById.TryGetValue(productId.Value, out var selectedProd)
                    ? $"Товар: {selectedProd.Name}"
                    : "Товар: Все товары";

                var builder = new ExcelBuilder()
                    .SetTitle("История продаж товаров по клиентам")
                    .SetSubtitle($"Период: с {start:dd.MM.yyyy} по {dateTo:dd.MM.yyyy} | {filterLabel}")
                    .SetHeaders(
                        "№ чека",
                        "Дата продажи",
                        "Клиент",
                        "Товар",
                        "Кол-во, шт.",
                        "Цена продажи, руб.",
                        "Сумма, руб.",
                        "Прибыль, руб.");

                foreach (var row in reportRows)
                {
                    builder.AddRow(
                        row.SaleId,
                        row.SaleDate.ToLocalTime().ToString("dd.MM.yyyy HH:mm"),
                        row.ClientName,
                        row.ProductName,
                        row.Count,
                        row.PriceAtSale,
                        row.Sum,
                        row.Profit);
                }

                builder.SetTotalRow(
                    "",
                    "",
                    "",
                    "ИТОГО:",
                    reportRows.Sum(x => x.Count),
                    "",
                    reportRows.Sum(x => x.Sum),
                    reportRows.Sum(x => x.Profit));

                builder.Build(filePath);
                _logger.LogInformation("Отчет 2 (Excel) успешно сохранен: {FilePath}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Отчета 2 (Excel)");
                throw;
            }
        }

        public void GenerateSalesPiePdfReport(string filePath, DateTime targetDate)
        {
            _logger.LogInformation(
                "Запуск Отчета 3 (PDF). Файл: {FilePath}, Дата: {Date:dd.MM.yyyy}",
                filePath, targetDate);

            try
            {
                var dateOnly = targetDate.Date;

                var categories = _categoryRepository.GetAll().ToDictionary(c => c.Id, c => c.Name);
                var products = _productRepository.GetAll().ToDictionary(p => p.Id, p => p);
                var saleIds = _saleRepository.GetAll()
                    .Where(s => s.SaleDate.Date == dateOnly)
                    .Select(s => s.Id)
                    .ToHashSet();

                var groupedByCategory = _saleProductRepository.GetAll()
                    .Where(sp => saleIds.Contains(sp.SaleId) && products.ContainsKey(sp.ProductId))
                    .GroupBy(sp =>
                    {
                        var prod = products[sp.ProductId];
                        return categories.TryGetValue(prod.CategoryId, out var catName)
                            ? catName
                            : "Без категории";
                    })
                    .ToDictionary(
                        g => g.Key,
                        g => (double)g.Sum(sp => sp.Count * sp.PriceAtSale));

                var builder = new PdfBuilder()
                    .AddHeader("Аналитический отчет по продажам (PDF)")
                    .AddText($"Дата среза: {dateOnly:dd.MM.yyyy}")
                    .AddText($"Всего чеков за дату: {saleIds.Count}")
                    .AddPieChart("Распределение выручки по категориям (руб.)", groupedByCategory);

                builder.Build(filePath);
                _logger.LogInformation("Отчет 3 (PDF) успешно сохранен: {FilePath}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Отчета 3 (PDF)");
                throw;
            }
        }
    }
}