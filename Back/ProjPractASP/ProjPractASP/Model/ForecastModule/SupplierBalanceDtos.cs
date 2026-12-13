namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Результат отчёта
    /// </summary>
    public class SupplierBalanceDtos
    {
        /// <summary>
        /// Параметры запроса баланса поставщика
        /// </summary>
        public class SupplierBalanceRequestDto
        {
            /// <summary>
            /// Exmp^ "2026.09"
            /// </summary>
            public string MonthFrom { get; set; } = string.Empty;
            /// <summary>
            /// Exmp^ "2026.11"
            /// </summary>
            public string MonthTo { get; set; } = string.Empty;
            /// <summary>
            /// null/пусто = все
            /// </summary>
            public List<long>? SupplierCodes { get; set; }
            /// <summary>
            /// по умолчанию = 1-е число месяца "с"
            /// </summary>
            public DateTime? CalculationDate { get; set; }
        }

        /// <summary>
        /// Строка баланса: один поставщик + договор + месяц
        /// </summary>
        public class SupplierBalanceRow
        {
            public long SupplierCode { get; set; }
            public string SupplierName { get; set; } = string.Empty;
            public long ContractCode { get; set; }
            public string Month { get; set; } = string.Empty;

            /// <summary>
            /// Долг на начало месяца
            /// </summary>
            public decimal DebtStart { get; set; }
            /// <summary>
            /// Отгрузка факт
            /// </summary>
            public decimal ShipmentFact { get; set; }
            /// <summary>
            /// Отгрузка прогноз
            /// </summary>
            public decimal ShipmentForecast { get; set; }
            /// <summary>
            /// Отгрузка за месяц (факт+прогноз)
            /// </summary>
            public decimal ShipmentTotal { get; set; }
            /// <summary>
            /// Прогноз оплат за месяц
            /// </summary>
            public decimal PaymentForecast { get; set; }
            /// <summary>
            /// Долг на конец месяца
            /// </summary>
            public decimal DebtEnd { get; set; }
        }

        /// <summary>
        /// Результат отчёта
        /// </summary>
        public class SupplierBalanceResult
        {
            public string MonthFrom { get; set; } = string.Empty;
            public string MonthTo { get; set; } = string.Empty;
            public DateTime CalculationDate { get; set; }
            public List<SupplierBalanceRow> Rows { get; set; } = new();
        }
    }
}
