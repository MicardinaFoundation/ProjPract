using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Отгрузки от поставщиков (фактические)
    /// </summary>
    public class Shipment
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
    }
}
