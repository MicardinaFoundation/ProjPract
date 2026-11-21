using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Результат расчёта
    /// <para>Прогноз отгрузки</para>
    /// </summary>
    public class ForecastShipment
    {
        [Key]
        public int Id { get; set; }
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


    }
}
