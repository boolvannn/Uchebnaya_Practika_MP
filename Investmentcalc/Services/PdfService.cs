using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Investmentcalc.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Investmentcalc.Services;

public class PdfService
{
    public async Task<string> GenerateCalculationReport(
        Calculation calculation,
        List<YearlyData> yearlyData)
    {
        var folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "InvestmentReports");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var safeName = calculation.Name
            .Replace(" ", "_")
            .Replace("\\", "")
            .Replace("/", "")
            .Replace(":", "")
            .Replace("*", "")
            .Replace("?", "")
            .Replace("\"", "")
            .Replace("<", "")
            .Replace(">", "")
            .Replace("|", "");

        var fileName = $"Расчет_{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        var filePath = Path.Combine(folderPath, fileName);

        await Task.Run(() =>
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text($"Расчёт инвестиций: {calculation.Name}")
                        .SemiBold().FontSize(20);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(col =>
                        {
                            col.Item().Text("Параметры расчёта").SemiBold().FontSize(16);
                            col.Item().PaddingTop(10).Text($"Начальная сумма: {calculation.InitialAmount:N0} ₽");
                            col.Item().Text($"Ежемесячный взнос: {calculation.MonthlyContribution:N0} ₽");
                            col.Item().Text($"Годовая доходность: {calculation.AnnualReturn}%");
                            col.Item().Text($"Период: {calculation.Period} лет");

                            col.Item().PaddingTop(20).Text("Детализация по годам").SemiBold().FontSize(16);

                            col.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text("Год");
                                    header.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text("Сумма");
                                    header.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text("Взнос");
                                    header.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text("Доходность");
                                });

                                foreach (var year in yearlyData)
                                {
                                    table.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text(year.Year.ToString());
                                    table.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text(year.Total);
                                    table.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text(year.Contribution);
                                    table.Cell().BorderBottom(1).BorderColor("#CCCCCC").PaddingVertical(5).Text(year.Returns);
                                }
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Создано: {DateTime.Now:dd.MM.yyyy HH:mm}");
                });
            }).GeneratePdf(filePath);
        });

        // Выводим путь для информации
        Console.WriteLine($"PDF сохранен в: {filePath}");

        return filePath;
    }
}
