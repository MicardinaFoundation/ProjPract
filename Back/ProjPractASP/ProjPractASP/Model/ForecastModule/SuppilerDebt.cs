using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Долг перед поставщиками входящий
    /// </summary>
    public class SuppilerDebt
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
        public DateTime DebtDate { get; set; }
        /// <summary>
        /// Сумма долга
        /// </summary>
        public decimal DebtAmount { get; set; }

    }
}
