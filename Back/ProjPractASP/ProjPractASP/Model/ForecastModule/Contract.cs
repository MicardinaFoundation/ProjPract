using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Договоры
    /// </summary>
    public class Contract
    {
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Код компании (клиента)
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Внутренний номер договора
        /// </summary>
        public long ContractCode { get; set; }
        /// <summary>
        /// Внешний номер
        /// </summary>
        public string ExternalNumber { get; set; } = string.Empty;
        public DateTime ContractDate { get; set; }
    }
}
