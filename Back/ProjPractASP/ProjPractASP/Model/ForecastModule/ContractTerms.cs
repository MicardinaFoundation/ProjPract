using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Условия договоров
    /// </summary>
    public class ContractTerms
    {
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Внутренний номер договора
        /// <para>Пример: 245</para>
        /// </summary>
        public long ContractCode { get; set; }
        /// <summary>
        /// Текстовое представление даты размещения заказа
        /// <para>Пример: 2026.08</para>
        /// </summary>
        public string OrderYearMonth { get; set; } = string.Empty;
        /// <summary>
        /// Дней отсрочки
        /// </summary>
        public int PaymentDelayDays { get; set; }


        /// <summary>
        /// Слияние внутреннего номера и Даты
        /// <para>Пример: 245 и 2026.08 = 2452026.08</para>
        /// </summary>
        public string CombineContractCodeAndDate { get; set; } = string.Empty;
    }
}
