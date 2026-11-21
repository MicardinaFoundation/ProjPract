using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Доли отгрузки заказов по месяцам
    /// </summary>
    public class ShipmentShare
    {
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Код поставщика
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Доля в месяце заказа
        /// </summary>
        public long ShareMouth0 { get; set; }
        /// <summary>
        /// Доля в месяце заказа + 1
        /// </summary>
        public long ShareMouth1 { get; set; }
        /// <summary>
        /// Доля в месяце заказа + 2
        /// </summary>
        public long ShareMouth2 { get; set; }

    }
    public class ShipmentShareDto
    {
        public int Id { get; set; }

        /// <summary>
        /// Код поставщика
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Доля в месяце заказа
        /// </summary>
        public decimal ShareMouth0 { get; set; }
        /// <summary>
        /// Доля в месяце заказа + 1
        /// </summary>
        public decimal ShareMouth1 { get; set; }
        /// <summary>
        /// Доля в месяце заказа + 2
        /// </summary>
        public decimal ShareMouth2 { get; set; }

    }

}
