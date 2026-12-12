using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ComputerSales.Builders
{
    public class ExcelBuilder
    {
        private string _title = string.Empty;
        private string _subtitle = string.Empty;
        private string[] _headers = Array.Empty<string>();
        private readonly List<object[]> _rows = new();
        private object[]? _totalRow;

        public ExcelBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }

        public ExcelBuilder SetSubtitle(string subtitle)
        {
            _subtitle = subtitle;
            return this;
        }

        public ExcelBuilder SetHeaders(params string[] headers)
        {
            if (headers == null || headers.Length == 0)
                throw new ArgumentException("Список колонок не может быть пустым.", nameof(headers));

            _headers = headers;
            return this;
        }

        public ExcelBuilder AddRow(params object[] values)
        {
            if (_headers.Length == 0)
                throw new InvalidOperationException("Сначала задайте заголовки колонок через SetHeaders().");

            if (values.Length != _headers.Length)
                throw new ArgumentException($"Ожидалось {_headers.Length} колонок, получено {values.Length}.");

            _rows.Add(values);
            return this;
        }

        public ExcelBuilder SetTotalRow(params object[] values)
        {
            if (_headers.Length == 0)
                throw new InvalidOperationException("Сначала задайте заголовки колонок через SetHeaders().");

            if (values.Length != _headers.Length)
                throw new ArgumentException($"В строке 'Итого' ожидалось {_headers.Length} колонок, получено {values.Length}.");

            _totalRow = values;
            return this;
        }

        public void Build(string filePath)
        {
            using var document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var worksheet = new Worksheet();

            var columns = new Columns();
            for (int colIdx = 0; colIdx < _headers.Length; colIdx++)
            {
                int maxLen = _headers[colIdx]?.Length ?? 10;

                foreach (var r in _rows)
                {
                    if (colIdx < r.Length && r[colIdx] != null)
                    {
                        int len = r[colIdx].ToString()!.Length;
                        if (len > maxLen) maxLen = len;
                    }
                }

                if (_totalRow != null && colIdx < _totalRow.Length && _totalRow[colIdx] != null)
                {
                    int len = _totalRow[colIdx].ToString()!.Length;
                    if (len > maxLen) maxLen = len;
                }

                double width = Math.Max(maxLen + 5, 12);
                columns.Append(new Column
                {
                    Min = (uint)(colIdx + 1),
                    Max = (uint)(colIdx + 1),
                    Width = width,
                    BestFit = true,
                    CustomWidth = true
                });
            }
            worksheet.Append(columns);

            var sheetData = new SheetData();
            worksheet.Append(sheetData);
            worksheetPart.Worksheet = worksheet;

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });

            uint rowIndex = 1;

            if (!string.IsNullOrWhiteSpace(_title))
            {
                var titleRow = new Row { RowIndex = rowIndex++ };
                titleRow.Append(CreateTextCell(1, titleRow.RowIndex, _title, styleIndex: 1));
                sheetData.Append(titleRow);
            }

            if (!string.IsNullOrWhiteSpace(_subtitle))
            {
                var subRow = new Row { RowIndex = rowIndex++ };
                subRow.Append(CreateTextCell(1, subRow.RowIndex, _subtitle, styleIndex: 0));
                sheetData.Append(subRow);
            }

            rowIndex++;

            var headerRow = new Row { RowIndex = rowIndex++ };
            for (int i = 0; i < _headers.Length; i++)
            {
                headerRow.Append(CreateTextCell(i + 1, headerRow.RowIndex, _headers[i], styleIndex: 2));
            }
            sheetData.Append(headerRow);

            foreach (var r in _rows)
            {
                var dataRow = new Row { RowIndex = rowIndex++ };
                for (int i = 0; i < r.Length; i++)
                {
                    dataRow.Append(CreateValueCell(i + 1, dataRow.RowIndex, r[i], styleIndex: 3));
                }
                sheetData.Append(dataRow);
            }

            if (_totalRow != null)
            {
                var totalRow = new Row { RowIndex = rowIndex };
                for (int i = 0; i < _totalRow.Length; i++)
                {
                    totalRow.Append(CreateValueCell(i + 1, totalRow.RowIndex, _totalRow[i], styleIndex: 4));
                }
                sheetData.Append(totalRow);
            }

            workbookPart.Workbook.Save();
        }

        private static Cell CreateTextCell(int colIndex, uint rowIndex, string text, uint styleIndex)
        {
            return new Cell
            {
                CellReference = GetColumnName(colIndex) + rowIndex,
                DataType = CellValues.String,
                CellValue = new CellValue(text ?? string.Empty),
                StyleIndex = styleIndex
            };
        }

        private static Cell CreateValueCell(int colIndex, uint rowIndex, object value, uint styleIndex)
        {
            var cellRef = GetColumnName(colIndex) + rowIndex;
            if (value is int or long or decimal or double or float)
            {
                return new Cell
                {
                    CellReference = cellRef,
                    DataType = CellValues.Number,
                    CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "0"),
                    StyleIndex = styleIndex
                };
            }

            return new Cell
            {
                CellReference = cellRef,
                DataType = CellValues.String,
                CellValue = new CellValue(value?.ToString() ?? string.Empty),
                StyleIndex = styleIndex
            };
        }

        private static string GetColumnName(int columnIndex)
        {
            string name = string.Empty;
            while (columnIndex > 0)
            {
                int modulo = (columnIndex - 1) % 26;
                name = Convert.ToChar('A' + modulo) + name;
                columnIndex = (columnIndex - modulo) / 26;
            }
            return name;
        }

        private static Stylesheet CreateStylesheet()
        {
            var fonts = new Fonts(
                new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
                new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" }),
                new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" })
            );

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                new Fill(new PatternFill(new ForegroundColor { Rgb = "FFD9E1F2" }) { PatternType = PatternValues.Solid })
            );

            var borders = new Borders(
                new Border(),
                new Border(
                    new LeftBorder { Style = BorderStyleValues.Thin },
                    new RightBorder { Style = BorderStyleValues.Thin },
                    new TopBorder { Style = BorderStyleValues.Thin },
                    new BottomBorder { Style = BorderStyleValues.Thin }
                )
            );

            var cellFormats = new CellFormats(
                new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
                new CellFormat { FontId = 1, FillId = 0, BorderId = 0 },
                new CellFormat { FontId = 2, FillId = 2, BorderId = 1, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center } },
                new CellFormat { FontId = 0, FillId = 0, BorderId = 1 },
                new CellFormat { FontId = 2, FillId = 2, BorderId = 1 }
            );

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }
    }
}