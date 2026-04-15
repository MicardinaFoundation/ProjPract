namespace ProjPractASP.Model
{
    public class VariantAddDto
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public int CompanyCode { get; set; }

        /// <summary>
        /// Код клиента
        /// </summary>
        public int ClientCompanyCode { get; set; }
        /// <summary>
        /// Код документа
        /// </summary>
        public int DocumentCode { get; set; }
        /// <summary>
        /// Вид документа:
        /// Если true - Счёт;
        /// Если false - Платёж;
        /// </summary>
        public bool IsDocumentPayment { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public int TermsOfPayment { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public double PaymentCoust { get; set; }

    }
}
