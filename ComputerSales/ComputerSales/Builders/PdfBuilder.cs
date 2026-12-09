using System.Collections.Generic;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace ComputerSales.Builders
{
    public class PdfBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder()
        {
            _document = new Document();
            _document.Styles["Normal"]!.Font.Name = "Arial";
            _document.Styles["Normal"]!.Font.Size = 11;
            _section = _document.AddSection();
        }

        public PdfBuilder AddHeader(string text)
        {
            var p = _section.AddParagraph(text);
            p.Format.Font.Size = 16;
            p.Format.Font.Bold = true;
            p.Format.SpaceAfter = Unit.FromCentimeter(0.4);
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            var p = _section.AddParagraph(text);
            p.Format.SpaceAfter = Unit.FromCentimeter(0.3);
            return this;
        }

        public PdfBuilder AddPieChart(string chartTitle, Dictionary<string, double> data)
        {
            if (data.Count == 0)
            {
                AddText("Нет данных для построения диаграммы за выбранную дату.");
                return this;
            }

            var chart = new Chart(ChartType.Pie2D)
            {
                Width = Unit.FromCentimeter(15),
                Height = Unit.FromCentimeter(10)
            };

            chart.HeaderArea.AddParagraph(chartTitle);
            chart.HeaderArea.Format.Font.Bold = true;
            chart.HeaderArea.Format.Font.Size = 12;

            var series = chart.SeriesCollection.AddSeries();
            series.ChartType = ChartType.Pie2D;
            series.HasDataLabel = true;
            series.DataLabel.Type = DataLabelType.Value;
            series.DataLabel.Position = DataLabelPosition.OutsideEnd;

            var xSeries = chart.XValues.AddXSeries();

            foreach (var item in data)
            {
                xSeries.Add(item.Key);
                series.Add(item.Value);
            }

            chart.RightArea.AddLegend();

            _section.Add(chart);
            return this;
        }

        public void Build(string filePath)
        {
            var renderer = new PdfDocumentRenderer()
            {
                Document = _document
            };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}