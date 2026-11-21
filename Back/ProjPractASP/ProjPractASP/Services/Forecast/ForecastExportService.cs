using OfficeOpenXml;
using OfficeOpenXml.Style;
using ProjPractASP.Model.ForecastModule;
using System.Drawing;

namespace ProjPractASP.Services.Forecast
{
    public interface IExportService
    {
        byte[] ExportForecastToExcel(ForecastResult result);
    }

    public class ForecastExportService : IExportService
    {
        public byte[] ExportForecastToExcel(ForecastResult result)
        {
            ExcelPackage.License.SetNonCommercialOrganization("Forec");

            using var package = new ExcelPackage();


            var ws1 = package.Workbook.Worksheets.Add("Фактические отгрузки");
            BuildActualSheet(ws1, result);

            var ws2 = package.Workbook.Worksheets.Add("Прогнозные отгрузки");
            BuildForecastSheet(ws2, result);

            var ws3 = package.Workbook.Worksheets.Add("Сводка по датам");
            BuildSummarySheet(ws3, result);
            return package.GetAsByteArray();

        }


        private void BuildActualSheet(ExcelWorksheet ws, ForecastResult result)
        {
            // Заголовок
            ws.Cells[1, 1].Value = "График платежей для уже состоявшихся и неоплаченных отгрузок";
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.Font.Size = 14;
            //ws.MergedCells[1, 1];

            // Параметры
            ws.Cells[3, 1].Value = "Дата начала расчёта:";
            ws.Cells[3, 2].Value = result.CalculationStartDate.ToString("dd.MM.yyyy");
            ws.Cells[4, 1].Value = "Код поставщика:";
            ws.Cells[4, 2].Value = result.SuppilerCode;
            ws.Cells[5, 1].Value = "Название поставщика:";
            ws.Cells[5, 2].Value = result.SuppilerName;
            ws.Cells[6, 1].Value = "Код договора:";
            ws.Cells[6, 2].Value = result.ContractCode;
            ws.Cells[7, 1].Value = "Долг на дату начала расчёта:";
            ws.Cells[7, 2].Value = result.DebtOnStartDate;
            ws.Cells[7, 2].Style.Numberformat.Format = "#,##0";

            for (int r = 3; r <= 6; r++)
                ws.Cells[r, 1].Style.Font.Bold = true;

            // Заголовки таблицы
            int headerRow = 9;
            var headers = new[]
            {
                "Код поставщика", "Код договора", "Номер заказа",
                "Номер документа", "Дата отгрузки", "Сумма отгрузки, руб.",
                "Дата платежа по условию", "Прогнозная дата платежа", "Сумма платежа"
            };

            for (int c = 0; c < headers.Length; c++)
            {
                ws.Cells[headerRow, c + 1].Value = headers[c];
                ws.Cells[headerRow, c + 1].Style.Font.Bold = true;
                ws.Cells[headerRow, c + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[headerRow, c + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(68, 114, 196));
                ws.Cells[headerRow, c + 1].Style.Font.Color.SetColor(Color.White);
                ws.Cells[headerRow, c + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Данные
            int row = headerRow + 1;
            foreach (var item in result.ActualPayments)
            {
                ws.Cells[row, 1].Value = item.SuppilerCode;
                ws.Cells[row, 2].Value = item.ContractCode;
                ws.Cells[row, 3].Value = item.OrderNumber;
                ws.Cells[row, 4].Value = item.ShipmentDocNumber;
                ws.Cells[row, 5].Value = item.ShipmentDate;
                ws.Cells[row, 5].Style.Numberformat.Format = "dd.MM.yyyy";
                ws.Cells[row, 6].Value = item.ShipmentAmount;
                ws.Cells[row, 6].Style.Numberformat.Format = "#,##0";
                ws.Cells[row, 7].Value = item.PaymentDateByTerms;
                ws.Cells[row, 7].Style.Numberformat.Format = "dd.MM.yyyy";
                ws.Cells[row, 8].Value = item.ForecastPaymentDate;
                ws.Cells[row, 8].Style.Numberformat.Format = "dd.MM.yyyy";
                ws.Cells[row, 9].Value = item.PaymentAmount;
                ws.Cells[row, 9].Style.Numberformat.Format = "#,##0";

                // Подсветка скорректированных строк
                if (item.WasAjusted)
                {
                    for (int c = 1; c <= 9; c++)
                    {
                        ws.Cells[row, c].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[row, c].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 242, 204));
                    }
                }

                row++;
            }

            // Итого
            ws.Cells[row, 8].Value = "Итого:";
            ws.Cells[row, 8].Style.Font.Bold = true;
            ws.Cells[row, 9].Value = result.ActualPayments.Sum(x => x.PaymentAmount);
            ws.Cells[row, 9].Style.Numberformat.Format = "#,##0";
            ws.Cells[row, 9].Style.Font.Bold = true;

            ws.Cells.AutoFitColumns();
        }
        private void BuildForecastSheet(ExcelWorksheet ws, ForecastResult result)
        {
            ws.Cells[1, 1].Value = "График платежей для будущих (прогнозных) отгрузок";
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.Font.Size = 14;
            //ws.MergeCells[1, 1, 1, 8];

            int headerRow = 3;
            var headers = new[]
            {
                "Код поставщика", "Код договора", "Номер заказа",
                "Год.месяц прогноза", "Прогнозная дата отгрузки",
                "Сумма отгрузки, руб.", "Прогнозная дата платежа", "Сумма платежа"
            };

            for (int c = 0; c < headers.Length; c++)
            {
                ws.Cells[headerRow, c + 1].Value = headers[c];
                ws.Cells[headerRow, c + 1].Style.Font.Bold = true;
                ws.Cells[headerRow, c + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[headerRow, c + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(84, 130, 53));
                ws.Cells[headerRow, c + 1].Style.Font.Color.SetColor(Color.White);
                ws.Cells[headerRow, c + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            int row = headerRow + 1;
            foreach (var item in result.ForecastPayments)
            {
                ws.Cells[row, 1].Value = item.SuppilerCode;
                ws.Cells[row, 2].Value = item.ContractCode;
                ws.Cells[row, 3].Value = item.OrderNumber;
                ws.Cells[row, 4].Value = item.ForecastYearMonth;
                ws.Cells[row, 5].Value = item.ForecastShipmentDate;
                ws.Cells[row, 5].Style.Numberformat.Format = "dd.MM.yyyy";
                ws.Cells[row, 6].Value = item.ForecastShipmentAmount;
                ws.Cells[row, 6].Style.Numberformat.Format = "#,##0";
                ws.Cells[row, 7].Value = item.ForecastPaymentDate;
                ws.Cells[row, 7].Style.Numberformat.Format = "dd.MM.yyyy";
                ws.Cells[row, 8].Value = item.PaymentAmount;
                ws.Cells[row, 8].Style.Numberformat.Format = "#,##0";

                row++;
            }

            // Итого
            ws.Cells[row, 7].Value = "Итого:";
            ws.Cells[row, 7].Style.Font.Bold = true;
            ws.Cells[row, 8].Value = result.ForecastPayments.Sum(x => x.PaymentAmount);
            ws.Cells[row, 8].Style.Numberformat.Format = "#,##0";
            ws.Cells[row, 8].Style.Font.Bold = true;

            ws.Cells.AutoFitColumns();
        }
        private void BuildSummarySheet(ExcelWorksheet ws, ForecastResult result)
        {
            ws.Cells[1, 1].Value = "Сводка платежей по датам";
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.Font.Size = 14;
            //ws.MergeCells[1, 1, 1, 3];

            // Объединяем фактические и прогнозные платежи по датам
            var summary = result.ActualPayments
                .Select(x => new { Date = x.ForecastPaymentDate, Amount = x.PaymentAmount })
                .Concat(result.ForecastPayments
                    .Select(x => new { Date = x.ForecastPaymentDate, Amount = x.PaymentAmount }))
                .GroupBy(x => x.Date)
                .OrderBy(g => g.Key)
                .Select(g => new { Date = g.Key, Total = g.Sum(x => x.Amount) })
                .ToList();

            int headerRow = 3;
            ws.Cells[headerRow, 1].Value = "Дата платежа";
            ws.Cells[headerRow, 2].Value = "Сумма платежа, руб.";
            ws.Cells[headerRow, 3].Value = "Нарастающий итог";

            for (int c = 1; c <= 3; c++)
            {
                ws.Cells[headerRow, c].Style.Font.Bold = true;
                ws.Cells[headerRow, c].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[headerRow, c].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(191, 144, 0));
                ws.Cells[headerRow, c].Style.Font.Color.SetColor(Color.White);
                ws.Cells[headerRow, c].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            int row = headerRow + 1;
            decimal cumulative = 0;

            foreach (var item in summary)
            {
                cumulative += item.Total;
                ws.Cells[row, 1].Value = item.Date;
                ws.Cells[row, 1].Style.Numberformat.Format = "dd.MM.yyyy";
                ws.Cells[row, 2].Value = item.Total;
                ws.Cells[row, 2].Style.Numberformat.Format = "#,##0";
                ws.Cells[row, 3].Value = cumulative;
                ws.Cells[row, 3].Style.Numberformat.Format = "#,##0";
                row++;
            }

            // Итого
            ws.Cells[row, 1].Value = "Итого:";
            ws.Cells[row, 1].Style.Font.Bold = true;
            ws.Cells[row, 2].Value = summary.Sum(x => x.Total);
            ws.Cells[row, 2].Style.Numberformat.Format = "#,##0";
            ws.Cells[row, 2].Style.Font.Bold = true;

            ws.Cells.AutoFitColumns();
        }
    }
}
