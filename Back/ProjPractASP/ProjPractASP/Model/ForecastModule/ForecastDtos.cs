namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Входные параметры для расчёта
    /// </summary>
    public class ForecastRequestDto
    {
        /// <summary>
        /// Дата начала расчёта
        /// </summary>
        public DateTime CalculationStartDate { get; set; }
        /// <summary>
        /// Код поставщика
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Внутренний номер договора
        /// </summary>
        public long ContractCode { get; set; }

    }
    /// <summary>
    /// Элемент графика платежей по фактическим отгрузкам
    /// </summary>
    public class ActualPaymentItem
    {
        /// <summary>
        /// Код поставщика
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Внутренний номер договора
        /// </summary>
        public long ContractCode { get; set; }
        /// <summary>
        /// Номер заказа
        /// </summary>
        public long OrderNumber { get; set; }
        /// <summary>
        /// Номер документа отгрузки
        /// </summary>
        public long ShipmentDocNumber { get; set; }
        /// <summary>
        /// Дата документа отгрузки
        /// </summary>
        public DateTime ShipmentDate { get; set; }
        /// <summary>
        /// Сумма отгрузки
        /// </summary>
        public decimal ShipmentAmount { get; set; }
        /// <summary>
        /// Дата платежа по условию
        /// </summary>
        public DateTime PaymentDateByTerms { get; set; }
        /// <summary>
        /// Прогнозная дата платежа
        /// </summary>
        public DateTime ForecastPaymentDate { get; set; }
        /// <summary>
        /// Сумма платежа
        /// </summary>
        public decimal PaymentAmount { get; set; }


        /// <summary>
        /// Был ли документ урезан
        /// </summary>
        public bool WasAjusted { get; set; }

    }
    /// <summary>
    /// Элемент графика платежей по прогнозным отгрузкам
    /// </summary>
    public class ForecastPaymentItem
    {
        /// <summary>
        /// Код поставщика
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Внутренний номер договора
        /// </summary>
        public long ContractCode { get; set; }
        /// <summary>
        /// Номер заказа
        /// </summary>
        public long OrderNumber { get; set; }
        /// <summary>
        /// Текстовое представление даты
        /// <para>Пример: 2026.08</para>
        /// </summary>
        public string ForecastYearMonth { get; set; } = string.Empty;
        public DateTime ForecastShipmentDate { get; set; }
        public decimal ForecastShipmentAmount { get; set; }
        /// <summary>
        /// Прогнозная дата платежа
        /// </summary>
        public DateTime ForecastPaymentDate { get; set; }
        /// <summary>
        /// Сумма платежа
        /// </summary>
        public decimal PaymentAmount { get; set; }
    }
    /// <summary>
    /// Общий результат
    /// </summary>
    public class ForecastResult
    {
        /// <summary>
        /// Дата начала расчёта
        /// </summary>
        public DateTime CalculationStartDate { get; set; }
        /// <summary>
        /// Код поставщика
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Внутренний номер договора
        /// </summary>
        public long ContractCode { get; set; }
        public string SuppilerName { get; set; } = string.Empty;
        public decimal DebtOnStartDate { get; set; }
        public decimal DebtCalculated {  get; set; }
        public decimal DebtDifference { get; set; }
        public List<ActualPaymentItem> ActualPayments { get; set; } = new();
        public List<ForecastPaymentItem> ForecastPayments { get; set; } = new();
    }
}
