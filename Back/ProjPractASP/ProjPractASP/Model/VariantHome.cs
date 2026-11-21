using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model
{
    public class VariantHome
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }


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
        /// Вид документа
        /// </summary>
        public string DocumentPayment { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public long TermsOfPayment { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public double PaymentCoust { get; set; }

    }
    public class VariantPayment
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }


        /// <summary>
        /// Код клиента
        /// </summary>
        public long ClientCompanyCode { get; set; }
        /// <summary>
        /// Номер док. счёта
        /// </summary>
        public long DocumentCheckNum { get; set; }

        /// <summary>
        /// Дата док. счёта
        /// </summary>
        public DateTime DocumentCheckData { get; set; }
        public string DocumentCheckDataStr { get; set; }


        /// <summary>
        /// Условие платежа
        /// </summary>
        public long TermsOfPayment { get; set; }

        /// <summary>
        /// Номер док. платежа
        /// </summary>
        public long DocumentPaymentNum { get; set; }

        /// <summary>
        /// Дата док. платежа
        /// </summary>
        public DateTime DocumentPaymentData { get; set; }
        public string DocumentPaymentDataStr { get; set; }

        /// <summary>
        /// Кол-во дней до оплаты
        /// </summary>
        public long PaydayCount { get; set; }



        /// <summary>
        /// Сумма счёта
        /// </summary>
        public double CheckCoust { get; set; }
        /// <summary>
        /// Сумма платежа
        /// </summary>
        public double PaymentCoust { get; set; }


        /// <summary>
        /// Сумма платежа к счету
        /// </summary>
        public double PaymentToInvoiceAmount { get; set; }
        /// <summary>
        /// Остаток
        /// </summary>
        public double RemainingAmount { get; set; }

        /// <summary>
        /// Доля в %
        /// </summary>
        public double ShareValue { get; set; }

        public string DescriptionDebt { get; set; }

    }
    public class VariantOverpaymentDebtors
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Код компании
        /// </summary>
        public int CompanyCode { get; set; }


        /// <summary>
        /// Код клиента
        /// </summary>
        public int ClientCompanyCode { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public int TermsOfPayment { get; set; }

        /// <summary>
        /// Кол-во дней до оплаты
        /// </summary>
        public int PaydayCount { get; set; }

        /// <summary>
        /// Остаток
        /// </summary>
        public double RemainingAmount { get; set; }
    }

    public class PaymentRun
    {
        public long CompanyCode;
        /// <summary>
        /// Счёт
        /// </summary>
        public decimal invoice;
        /// <summary>
        /// РАспределённый остаток
        /// </summary>
        public decimal invoiceAmount;
        /// <summary>
        /// Баланс
        /// </summary>
        public decimal balance;
        public bool isPayment;

    }

    public class ExcelRevDateModel
    {
        public IFormFile file { get; set; }

        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
    }
}
