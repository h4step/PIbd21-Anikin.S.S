using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ComputerSales.Builders
{
    public class WordBuilder
    {
        private readonly List<Action<Body>> _elements = new();

        public WordBuilder AddHeader(string text)
        {
            _elements.Add(body =>
            {
                var p = body.AppendChild(new Paragraph());
                var pPr = p.AppendChild(new ParagraphProperties());
                pPr.AppendChild(new SpacingBetweenLines { Before = "240", After = "120" });

                var run = p.AppendChild(new Run());
                var rPr = run.AppendChild(new RunProperties());
                rPr.AppendChild(new Bold());
                rPr.AppendChild(new FontSize { Val = "28" }); 
                run.AppendChild(new Text(text));
            });
            return this;
        }

        public WordBuilder AddText(string text)
        {
            _elements.Add(body =>
            {
                var p = body.AppendChild(new Paragraph());
                var run = p.AppendChild(new Run());
                var rPr = run.AppendChild(new RunProperties());
                rPr.AppendChild(new FontSize { Val = "24" }); 
                run.AppendChild(new Text(text));
            });
            return this;
        }

        public WordBuilder AddTable(IEnumerable<string[]> rows, int[] columnWidthsDxa)
        {
            var rowList = rows?.ToList() ?? new List<string[]>();
            if (rowList.Count == 0)
                return this;

            _elements.Add(body =>
            {
                var table = new Table();

                var tblProps = new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = BorderValues.Single, Size = 6 },
                        new BottomBorder { Val = BorderValues.Single, Size = 6 },
                        new LeftBorder { Val = BorderValues.Single, Size = 6 },
                        new RightBorder { Val = BorderValues.Single, Size = 6 },
                        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                        new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
                    ),
                    new TableLayout { Type = TableLayoutValues.Fixed }
                );
                table.AppendChild(tblProps);

                var grid = new TableGrid();
                foreach (var w in columnWidthsDxa)
                {
                    grid.AppendChild(new GridColumn { Width = w.ToString() });
                }
                table.AppendChild(grid);

                var headerCells = rowList.First().Select((text, idx) =>
                    CreateCell(text, columnWidthsDxa.ElementAtOrDefault(idx) > 0 ? columnWidthsDxa[idx] : 2000, isBold: true));
                var headerRow = new TableRow();
                headerRow.Append(headerCells);
                table.AppendChild(headerRow);

                var dataRows = rowList.Skip(1).Select(r =>
                {
                    var tr = new TableRow();
                    var cells = r.Select((text, idx) =>
                        CreateCell(text, columnWidthsDxa.ElementAtOrDefault(idx) > 0 ? columnWidthsDxa[idx] : 2000, isBold: false));
                    tr.Append(cells);
                    return tr;
                });

                foreach (var tr in dataRows)
                {
                    table.AppendChild(tr);
                }

                body.AppendChild(table);
            });

            return this;
        }

        public void Build(string filePath)
        {
            using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            var body = mainPart.Document.Body!;

            foreach (var action in _elements)
            {
                action(body);
            }

            mainPart.Document.Save();
        }

        private static TableCell CreateCell(string text, int widthDxa, bool isBold)
        {
            var tc = new TableCell();
            tc.AppendChild(new TableCellProperties(
                new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widthDxa.ToString() }
            ));

            var p = new Paragraph();
            var run = new Run();
            if (isBold)
            {
                run.AppendChild(new RunProperties(new Bold()));
            }
            run.AppendChild(new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
            p.AppendChild(run);
            tc.AppendChild(p);
            return tc;
        }
    }
}