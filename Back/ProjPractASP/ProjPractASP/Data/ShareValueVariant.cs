using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Data
{
    public class ShareValueVariant
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public long TermsOfPayment { get; set; }

        /// <summary>
        /// Кол-во дней до оплаты
        /// </summary>
        public long PaydayCount { get; set; }

        /// <summary>
        /// Доля в %
        /// </summary>
        public double ShareValue { get; set; }

    }
}
