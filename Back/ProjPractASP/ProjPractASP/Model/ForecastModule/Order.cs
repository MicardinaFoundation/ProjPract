using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Размещённые заказы поставщикам
    /// </summary>
    public class Order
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
        /// Текстовое представление даты размещения заказа
        /// <para>Пример: 2026.08</para>
        /// </summary>
        public string OrderYearMonth { get; set; } = string.Empty;
        /// <summary>
        /// Сумма заказа
        /// </summary>
        public decimal OrderAmount { get; set; }

    }
}
