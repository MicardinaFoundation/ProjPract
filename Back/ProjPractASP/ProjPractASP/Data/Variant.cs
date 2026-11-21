using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Data
{
    public class Variant
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }

        /// <summary>
        /// Код клиента
        /// </summary>
        public long ClientCompanyCode { get; set; }
        /// <summary>
        /// Код документа
        /// </summary>
        public long DocumentCode { get; set; }

        /// <summary>
        /// Дата публикации документа
        /// </summary>
        public DateTime DocumentData { get; set; }

        /// <summary>
        /// Вид документа:
        /// Если true - Счёт;
        /// Если false - Платёж;
        /// </summary>
        public bool IsDocumentPayment { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public long TermsOfPayment { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public double PaymentCoust { get; set; }

        public decimal Balance;
    }
}
