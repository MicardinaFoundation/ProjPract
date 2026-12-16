using OfficeOpenXml;
using OfficeOpenXml.Style;
using ProjPractASP.Model.ForecastModule;
using System.Drawing;
using static ProjPractASP.Model.ForecastModule.SupplierBalanceDtos;

namespace ProjPractASP.Services.Forecast
{
    public interface IExportService
    {
        byte[] ExportForecastToExcel(ForecastResult result);
        byte[] ExportSupplierBalanceToExcel(SupplierBalanceResult balance);
        byte[] ExportCombinedToExcel(ForecastResult forecast, SupplierBalanceResult balance);
    }

    public class ForecastExportService : IExportService
    {
        // Цвет схема
        private static readonly Color HeaderBlue = Color.FromArgb(68, 114, 196);
        private static readonly Color HeaderGreen = Color.FromArgb(84, 130, 53);
        private static readonly Color HeaderPurple = Color.FromArgb(112, 48, 160);
        private static readonly Color HeaderOrange = Color.FromArgb(191, 144, 0);
        private static readonly Color TotalRow = Color.FromArgb(217, 225, 242);
        private static readonly Color GroupRow = Color.FromArgb(237, 237, 237);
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
        public byte[] ExportSupplierBalanceToExcel(SupplierBalanceResult balance)
        {
            ExcelPackage.License.SetNonCommercialOrganization("ForecastingSystem");
            using var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add("Баланс поставщика");
            BuildBalanceSheet(ws, balance);

            return package.GetAsByteArray();
        }
        public byte[] ExportCombinedToExcel(ForecastResult forecast, SupplierBalanceResult balance)
        {
            ExcelPackage.License.SetNonCommercialOrganization("ForecastingSystem");
            using var package = new ExcelPackage();

            var ws1 = package.Workbook.Worksheets.Add("Фактические отгрузки");
            BuildActualSheet(ws1, forecast);

            var ws2 = package.Workbook.Worksheets.Add("Прогнозные отгрузки");
            BuildForecastSheet(ws2, forecast);

            var ws3 = package.Workbook.Worksheets.Add("Сводка по датам");
            BuildSummarySheet(ws3, forecast);

            var ws4 = package.Workbook.Worksheets.Add("Баланс поставщика");
            BuildBalanceSheet(ws4, balance);

            return package.GetAsByteArray();
        }
        private void BuildBalanceSheet(ExcelWorksheet ws, SupplierBalanceResult balance)
        {
            // ─── Заголовок ───
            ws.Cells[1, 1].Value = "Баланс поставщика";
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.Font.Size = 16;
            ws.Cells[1, 1].Style.Font.Color.SetColor(Color.FromArgb(112, 48, 160));
            //ws.MergeCells[1, 1, 1, 9];

            ws.Cells[2, 1].Value = "Сводный отчёт по обязательствам в разрезе поставщиков и договоров";
            ws.Cells[2, 1].Style.Font.Size = 10;
            ws.Cells[2, 1].Style.Font.Italic = true;
            ws.Cells[2, 1].Style.Font.Color.SetColor(Color.Gray);
            //ws.MergeCells[2, 1, 2, 9];

            // ─── Параметры отчёта ───
            ws.Cells[4, 1].Value = "Период:";
            ws.Cells[4, 2].Value = $"{FormatMonth(balance.MonthFrom)} — {FormatMonth(balance.MonthTo)}";
            ws.Cells[5, 1].Value = "Дата расчёта:";
            ws.Cells[5, 2].Value = balance.CalculationDate.ToString("dd.MM.yyyy");
            ws.Cells[6, 1].Value = "Сформировано:";
            ws.Cells[6, 2].Value = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            for (int r = 4; r <= 6; r++)
                ws.Cells[r, 1].Style.Font.Bold = true;

            // ─── Заголовки таблицы ───
            int headerRow = 8;
            var headers = new[]
            {
                "Код поставщика", "Поставщик", "Договор", "Месяц",
<<<<<<< HEAD
                "Долг на начало", /*"Отгрузка факт",*/ "Отгрузка прогноз",
=======
                "Долг на начало", "Отгрузка факт", "Отгрузка прогноз",
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                "Отгрузка итого", "Прогноз оплат", "Долг на конец"
            };

            for (int c = 0; c < headers.Length; c++)
            {
                var cell = ws.Cells[headerRow, c + 1];
                cell.Value = headers[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(HeaderPurple);
                cell.Style.Font.Color.SetColor(Color.White);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.White);
            }

            ws.Row(headerRow).Height = 30;

            // ─── Данные ───
            int row = headerRow + 1;
            var grouped = balance.Rows
                .GroupBy(r => new { r.SupplierCode, r.ContractCode })
                .OrderBy(g => g.Key.SupplierCode)
                .ThenBy(g => g.Key.ContractCode)
                .ToList();

            foreach (var group in grouped)
            {
                int groupStartRow = row;

                foreach (var item in group.OrderBy(r => r.Month))
                {
                    ws.Cells[row, 1].Value = item.SupplierCode;
                    ws.Cells[row, 2].Value = item.SupplierName;
                    ws.Cells[row, 3].Value = item.ContractCode;
                    ws.Cells[row, 4].Value = FormatMonth(item.Month);
                    ws.Cells[row, 5].Value = item.DebtStart;
<<<<<<< HEAD
                    //ws.Cells[row, 6].Value = item.ShipmentFact;
                    ws.Cells[row, 6].Value = item.ShipmentForecast;
                    ws.Cells[row, 7].Value = item.ShipmentTotal;
                    ws.Cells[row, 8].Value = item.PaymentForecast;
                    ws.Cells[row, 9].Value = item.DebtEnd;

                    // Форматирование
                    for (int c = 5; c <= 9; c++)
=======
                    ws.Cells[row, 6].Value = item.ShipmentFact;
                    ws.Cells[row, 7].Value = item.ShipmentForecast;
                    ws.Cells[row, 8].Value = item.ShipmentTotal;
                    ws.Cells[row, 9].Value = item.PaymentForecast;
                    ws.Cells[row, 10].Value = item.DebtEnd;

                    // Форматирование
                    for (int c = 5; c <= 10; c++)
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                        ws.Cells[row, c].Style.Numberformat.Format = "#,##0";

                    ws.Cells[row, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Подсветка отрицательного/положительного долга на конец
                    if (item.DebtEnd > 0)
<<<<<<< HEAD
                        ws.Cells[row, 9].Style.Font.Color.SetColor(Color.FromArgb(192, 0, 0));
                    else
                        ws.Cells[row, 9].Style.Font.Color.SetColor(Color.FromArgb(0, 128, 0));

                    ws.Cells[row, 7].Style.Font.Bold = true;

                    // Границы
                    for (int c = 1; c <= 9; c++)
=======
                        ws.Cells[row, 10].Style.Font.Color.SetColor(Color.FromArgb(192, 0, 0));
                    else
                        ws.Cells[row, 10].Style.Font.Color.SetColor(Color.FromArgb(0, 128, 0));

                    ws.Cells[row, 8].Style.Font.Bold = true;

                    // Границы
                    for (int c = 1; c <= 10; c++)
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                    {
                        ws.Cells[row, c].Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.FromArgb(200, 200, 200));
                    }

                    row++;
                }

                // ─── Итого по группе (поставщик + договор) ───
                ws.Cells[row, 1].Value = "Итого";
                //ws.MergeCells[row, 1, row, 4];
                //ws.Cells[row, 5].Value = group.First().DebtStart;
                //ws.Cells[row, 6].Value = group.Sum(r => r.ShipmentFact);
                //ws.Cells[row, 7].Value = group.Sum(r => r.ShipmentForecast);
                //ws.Cells[row, 8].Value = group.Sum(r => r.ShipmentTotal);
                //ws.Cells[row, 9].Value = group.Sum(r => r.PaymentForecast);
                //ws.Cells[row, 10].Value = group.Last().DebtEnd;
                ws.Cells[row, 5].Value = group.Sum(r => r.DebtStart);
<<<<<<< HEAD
                //ws.Cells[row, 6].Value = group.Sum(r => r.ShipmentFact);
                ws.Cells[row, 6].Value = group.Sum(r => r.ShipmentForecast);
                ws.Cells[row, 7].Value = group.Sum(r => r.ShipmentTotal);
                ws.Cells[row, 8].Value = group.Sum(r => r.PaymentForecast);
                ws.Cells[row, 9].Value = group.Sum(r => r.DebtEnd);

                for (int c = 1; c <= 9; c++)
=======
                ws.Cells[row, 6].Value = group.Sum(r => r.ShipmentFact);
                ws.Cells[row, 7].Value = group.Sum(r => r.ShipmentForecast);
                ws.Cells[row, 8].Value = group.Sum(r => r.ShipmentTotal);
                ws.Cells[row, 9].Value = group.Sum(r => r.PaymentForecast);
                ws.Cells[row, 10].Value = group.Sum(r => r.DebtEnd);

                for (int c = 1; c <= 10; c++)
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                {
                    ws.Cells[row, c].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[row, c].Style.Fill.BackgroundColor.SetColor(TotalRow);
                    ws.Cells[row, c].Style.Font.Bold = true;
                    ws.Cells[row, c].Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.FromArgb(150, 150, 150));
                }
<<<<<<< HEAD
                for (int c = 5; c <= 9; c++)
=======
                for (int c = 5; c <= 10; c++)
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                    ws.Cells[row, c].Style.Numberformat.Format = "#,##0";

                row++;
                row++; // пустая строка между группами
            }

            // ─── Общий итог ───
            row++;
            ws.Cells[row, 1].Value = "ОБЩИЙ ИТОГ";
            //ws.MergeCells[row, 1, row, 4];
            ws.Cells[row, 5].Value = balance.Rows.GroupBy(r => new { r.SupplierCode, r.ContractCode }).Sum(g => g.First().DebtStart);
<<<<<<< HEAD
            //ws.Cells[row, 6].Value = balance.Rows.Sum(r => r.ShipmentFact);
            ws.Cells[row, 6].Value = balance.Rows.Sum(r => r.ShipmentForecast);
            ws.Cells[row, 7].Value = balance.Rows.Sum(r => r.ShipmentTotal);
            ws.Cells[row, 8].Value = balance.Rows.Sum(r => r.PaymentForecast);
            ws.Cells[row, 9].Value = balance.Rows.GroupBy(r => new { r.SupplierCode, r.ContractCode }).Sum(g => g.Last().DebtEnd);

            for (int c = 1; c <= 9; c++)
=======
            ws.Cells[row, 6].Value = balance.Rows.Sum(r => r.ShipmentFact);
            ws.Cells[row, 7].Value = balance.Rows.Sum(r => r.ShipmentForecast);
            ws.Cells[row, 8].Value = balance.Rows.Sum(r => r.ShipmentTotal);
            ws.Cells[row, 9].Value = balance.Rows.Sum(r => r.PaymentForecast);
            ws.Cells[row, 10].Value = balance.Rows.GroupBy(r => new { r.SupplierCode, r.ContractCode }).Sum(g => g.Last().DebtEnd);

            for (int c = 1; c <= 10; c++)
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
            {
                ws.Cells[row, c].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[row, c].Style.Fill.BackgroundColor.SetColor(HeaderPurple);
                ws.Cells[row, c].Style.Font.Color.SetColor(Color.White);
                ws.Cells[row, c].Style.Font.Bold = true;
                ws.Cells[row, c].Style.Font.Size = 11;
            }
<<<<<<< HEAD
            for (int c = 5; c <= 9; c++)
=======
            for (int c = 5; c <= 10; c++)
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                ws.Cells[row, c].Style.Numberformat.Format = "#,##0";

            // ─── Ширина колонок ───
            ws.Column(1).Width = 15;
            ws.Column(2).Width = 25;
            ws.Column(3).Width = 12;
            ws.Column(4).Width = 12;
<<<<<<< HEAD
            for (int c = 5; c <= 9; c++)
=======
            for (int c = 5; c <= 10; c++)
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                ws.Column(c).Width = 18;

            // ─── Закрепление шапки ───
            ws.View.FreezePanes(headerRow + 1, 1);
        }

        private static string FormatMonth(string yearMonth)
        {
            if (string.IsNullOrEmpty(yearMonth)) return "";
            var parts = yearMonth.Split('.');
            if (parts.Length != 2) return yearMonth;
            return $"{parts[1]}.{parts[0]}";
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
