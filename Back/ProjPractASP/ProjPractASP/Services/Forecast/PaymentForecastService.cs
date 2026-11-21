using ProjPractASP.Data;
using ProjPractASP.Model.ForecastModule;

namespace ProjPractASP.Services.Forecast
{
    public class PaymentForecastService : IPaymentForecastService
    {
        private readonly CalculationDbContext _context;

        public PaymentForecastService(CalculationDbContext context)
        {
            _context = context;
        }

        public ForecastResult Calculate(ForecastRequestDto requestDto)
        {
            var name = _context.Suppilers.FirstOrDefault(x => requestDto.SuppilerCode == x.SuppilerCode)?.SuppilerName;
            var result = new ForecastResult
            {
                CalculationStartDate = requestDto.CalculationStartDate,
                SuppilerCode = requestDto.SuppilerCode,
                ContractCode = requestDto.ContractCode,
                SuppilerName = !string.IsNullOrEmpty(name) ? name : $"'{requestDto.SuppilerCode}' Company"
            };

            //Фактические неоплаченные отгрузки
            CalculateActualPayments(requestDto, result);

            //Прогнозируемые отгрузки и оплаты
            CalculateForecastPayments(requestDto, result);

            return result;
        }


        /// <summary>
        /// Расчёт фактической отгрузки
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="result"></param>
        private void CalculateActualPayments(ForecastRequestDto requestDto, ForecastResult result)
        {
            var startDate = requestDto.CalculationStartDate;

            //Определить сумму доллга на дату начала рачсёта
            SuppilerDebt? debt = _context.SuppilerDebts
                .Where(d => d.SuppilerCode == requestDto.SuppilerCode
                        && d.ContractCode == requestDto.ContractCode
                        && d.DebtDate <= startDate)
                .OrderByDescending(d => d.DebtDate)
                .FirstOrDefault();

            if (debt == null)
            {
                result.DebtOnStartDate = 0;
                return;
            }

            result.DebtOnStartDate = debt.DebtAmount;

            //Выбрать массив неоплаченных отгрузок
            //<para>Отбираем от последнего по дате, пока сумма не станет >= долга</para>
            List<Shipment> shipments = _context.Shipments
                .Where(s => s.SuppilerCode == requestDto.SuppilerCode
                        && s.ContractCode == requestDto.ContractCode)
                .OrderByDescending(s => s.ShipmentDate)
                .ThenByDescending(s => s.ShipmentDocNumber)
                .ToList();

            var selectedShipments = new List<(Shipment shipment, decimal amount)>();
            decimal runningTotal = 0;

            foreach (var shipment in shipments)
            {
                runningTotal += shipment.ShipmentAmount;

                selectedShipments.Add((shipment, shipment.ShipmentAmount));

                if (runningTotal >= debt.DebtAmount)
                {
                    //Если сумма превысила долг, то уменьшаем крайний документ
                    if (runningTotal > debt.DebtAmount)
                    {
                        decimal excess = runningTotal - debt.DebtAmount;
                        var last = selectedShipments[^1];
                        selectedShipments[^1] = (last.shipment, last.shipment.ShipmentAmount -  excess);
                    }
                    break;
                }
            }

            result.DebtCalculated = selectedShipments.Sum(x => x.amount);
            result.DebtDifference = result.DebtCalculated - result.DebtOnStartDate;


            foreach (var (shipment, amount) in selectedShipments)
            {
                //Найти месяц размещения заказа для данного документа
                var order = _context.Orders
                    .FirstOrDefault(o => o.OrderNumber == shipment.OrderNumber
                                    && o.SuppilerCode == requestDto.SuppilerCode
                                    && o.ContractCode == requestDto.ContractCode);

                int delayDays = GetDelayDays(requestDto.ContractCode, order?.OrderYearMonth);

                //Дата платежа по условию договора
                DateTime paymentDateByTerms = shipment.ShipmentDate.AddDays(delayDays);

                //Прогнозируемая дата платежа
                DateTime forecastPaymentDate;
                if (paymentDateByTerms >= startDate)
                {
                    //если дата в будущем - берём как есть
                    forecastPaymentDate = paymentDateByTerms;
                }
                else
                {
                    //если дата в прошлом / берём дату начала расчёта
                    forecastPaymentDate = startDate;
                }
                //Сдвигаем на рабочий день, если выходной/праздник
                forecastPaymentDate = ShiftToWorkingDay(forecastPaymentDate);

                result.ActualPayments.Add(new ActualPaymentItem
                {
                    SuppilerCode = shipment.SuppilerCode,
                    ContractCode = shipment.ContractCode,
                    OrderNumber = shipment.OrderNumber,
                    ShipmentDocNumber = shipment.ShipmentDocNumber,
                    ShipmentDate = shipment.ShipmentDate,
                    ShipmentAmount = shipment.ShipmentAmount,
                    PaymentDateByTerms = paymentDateByTerms,
                    ForecastPaymentDate = forecastPaymentDate,
                    PaymentAmount = amount,
                    WasAjusted = amount != shipment.ShipmentAmount,
                });
            }
            
            //Сортируем по прогнозной дате платежа
            result.ActualPayments = result.ActualPayments
                .OrderBy(x => x.ForecastPaymentDate)
                .ToList();
        }

        /// <summary>
        /// Расчёт прогнозируемой отгрузки
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="result"></param>
        private void CalculateForecastPayments(ForecastRequestDto requestDto, ForecastResult result)
        {
            //Получить доли отгрузки длыя поставщика
            var share = _context.ShipmentShares
                .FirstOrDefault(s => s.SuppilerCode == requestDto.SuppilerCode);
            if (share == null) return;

            //Получить размещённые заказы
            var orders = _context.Orders
                .Where(o => o.SuppilerCode == requestDto.SuppilerCode
                         && o.ContractCode == requestDto.ContractCode)
                .ToList();
            var actualSpliter = result.ActualPayments
                .DistinctBy(x => x.OrderNumber)
                .ToList();
            foreach (var order in orders)
            {

                if (actualSpliter != null)
                {
                    var targetActual = actualSpliter.FirstOrDefault(x => x.OrderNumber == order.OrderNumber);
                    if (targetActual != null) continue;
                }
                //определить отсрочку по месяцу размещения заказа
                int delayDays = GetDelayDays(order.ContractCode, order.OrderYearMonth);

                //разбить сумму заказа по месяцам по долям
                var (m0, m1, m2) = ParseYearMouth(order.OrderYearMonth);

                var mouthShares = new List<(DateOnly mouth, decimal share)>
                {
                    (m0, share.ShareMouth0),
                    (m1, share.ShareMouth1),
                    (m2, share.ShareMouth2),
                };

                foreach (var (mouth, sharePercent) in mouthShares)
                {
                    if (sharePercent == 0) continue;

                    //Сумма отгрузки в данном месяце
                    decimal mountAmount = Math.Round(order.OrderAmount * sharePercent, 0, MidpointRounding.AwayFromZero)/100;

                    //Количество каледарных дней в месяце
                    int daysInMouth = DateTime.DaysInMonth(mouth.Year, mouth.Month);

                    //сумма за один день
                    decimal dailyAmount = Math.Floor(mountAmount / daysInMouth);

                    //Остаток от деления (распределяем на первые дни)
                    decimal remainder = mountAmount - dailyAmount * daysInMouth;
                     
                    for (int day = 1; day <= daysInMouth; day++)
                    {
                        var shipmentDate = new DateTime(mouth.Year, mouth.Month, day);
                        decimal dayAmount = dailyAmount + (day <= remainder ? 1 : 0);

                        if (dailyAmount == 0) continue;

                        //Дата платежа по условию договора
                        DateTime paymentDate = shipmentDate.AddDays(delayDays);

                        //сдвиг на рабочий день
                        paymentDate = ShiftToWorkingDay(paymentDate);

                        result.ForecastPayments.Add(new()
                        {
                            SuppilerCode = order.SuppilerCode,
                            ContractCode = order.ContractCode,
                            OrderNumber = order.OrderNumber,
                            //ForecastYearMonth = order.OrderYearMonth,
                            ForecastYearMonth = $"{mouth.Month:00}.{mouth.Year}",
                            ForecastShipmentDate = shipmentDate,
                            ForecastShipmentAmount = dayAmount,
                            ForecastPaymentDate = paymentDate,
                            PaymentAmount = dayAmount
                        });
                    }
                }
            }

            var sors = result.ForecastPayments
                .OrderBy(x => x.ForecastShipmentDate)
                .ThenBy(x => x.ForecastShipmentDate)
                .ToList();
        }



        #region ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ

        /// <summary>
        /// Разбирает строку с датой и возвращает месяц, месяц+1 и месяц+2
        /// </summary>
        /// <param name="orderYearMonth"></param>
        /// <returns></returns>
        private (DateOnly m0, DateOnly m1, DateOnly m2) ParseYearMouth(string orderYearMonth, bool mirrorDate = false)
        {
            var parts = orderYearMonth.Split('.');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);

            var m0 = new DateOnly(year, month, 1);
            var m1 = m0.AddMonths(mirrorDate ? -1 : 1);
            var m2 = m0.AddMonths(mirrorDate ? 1 : 2);

            return(m0, m1, m2);
        }


        private static DateTime ShiftToWorkingDay(DateTime forecastPaymentDate)
        {
            var d = DateOnly.FromDateTime(forecastPaymentDate);
            var d1 = forecastPaymentDate;
            //var direction = 
            while (isNonWorkingDay(d)
                //|| BooleanWorkingDay(forecastPaymentDate)
                )
            {
                d = d.AddDays(1);
            }
            
            return d1;
        }

        #region - Справочники по праздникам -

        private static bool isNonWorkingDay(DateOnly date)
        {
            if(date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) return false;

            return PublicHolidays.Contains(date);
        }


        /// <summary>
        /// Праздничные дни (настраиваемый справичнык)
        /// </summary>
        private static readonly HashSet<DateOnly> PublicHolidays = new()
        {
            new DateOnly(2026,1,1),
            new DateOnly(2026,1,2),
            new DateOnly(2026,1,7),
            new DateOnly(2026,2,23),
            new DateOnly(2026,3,8),
            new DateOnly(2026,5,1),
            new DateOnly(2026,5,9),
            new DateOnly(2026,6,12),
            new DateOnly(2026,11,4),
        };

        /// <summary>
        /// Проверка даты на праздничный день
        /// </summary>
        /// <param name="date">Дата для сравнения</param>
        /// <returns>Если вводимая дата выпадает на праздничный день, то метод возвращает true. Иначе - false</returns>
        private static bool BooleanWorkingDay(DateTime date)
        {
            List<DateTime> RFHolidays = new List<DateTime>
                {
                    //Новогодние праздники
                    new DateTime(date.Year, 12, 31),
                    new DateTime(date.Year, 1, 1),
                    new DateTime(date.Year, 1, 2),
                    new DateTime(date.Year, 1, 3),
                    new DateTime(date.Year, 1, 4),
                    new DateTime(date.Year, 1, 5),
                    new DateTime(date.Year, 1, 6),
                    new DateTime(date.Year, 1, 7),
                    new DateTime(date.Year, 1, 8),

                    //День защитника отечества
                    new DateTime(date.Year, 2, 23),
                
                    //Женский день
                    new DateTime(date.Year, 3, 8),

                    //Праздник труда
                    new DateTime(date.Year, 5, 1),

                    //День победы
                    new DateTime(date.Year, 5, 9),

                    //День России
                    new DateTime(date.Year, 6, 12),

                    //День народного единства
                    new DateTime(date.Year, 11, 4),
                };

            if (RFHolidays.FirstOrDefault(x => x == date).Date == date)
            {
                return true;
            }
            else return false;
        }

        #endregion

        /// <summary>
        /// Получить дни отсрочки из условий договора (по внутреннему номеру) и месяцу размещения
        /// </summary>
        /// <param name="contractCode">Условие договора (Внутренний номер)</param>
        /// <param name="orderYearMonth">Месяц размещения (Что-то вродеЖ 2026ю09)</param>
        /// <returns>Дни отсрочки</returns>
        private int GetDelayDays(long contractCode, string? orderYearMonth)
        {
            if (string.IsNullOrEmpty(orderYearMonth)) return 0;

            var terms = _context.ContractTerms
                .FirstOrDefault(t => t.ContractCode == contractCode
                                    && t.OrderYearMonth == orderYearMonth);

            return terms?.PaymentDelayDays ?? 0;
        }

        #endregion
    }
}
