using ProjPractASP.Data;

namespace ProjPractASP.Model
{
    public class ForecastPaymentModel
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// Дата док. платежа
        /// </summary>
        public DateTime DocumentPaymentData { get; set; }
        public string DocumentPaymentDataStr { get; set; }


        /// <summary>
        /// Сумма платежа
        /// </summary>
        public double PaymentCoust { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public long TermsOfPayment { get; set; }


    }

    public class PaymentShare
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public long TermsOfPayment { get; set; }

        /// <summary>
        /// Доля в %
        /// </summary>
        public decimal ShareValue { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public decimal PaymentCoust { get; set; }

        /// <summary>
        /// Дата док. платежа
        /// </summary>
        public DateTime PaymentDate { get; set; }
        public string PaymentDateStr { get; set; }

        public decimal PaymentCheckCoust { get; set; }

    }

    public class PaymentMoney
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// Дата jgkfns
        /// </summary>
        public DateTime PaymentDate { get; set; }
        public string PaymentDateStr { get; set; }

        /// <summary>
        /// Условие платежа
        /// </summary>
        public long TermsOfPayment { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public decimal PaymentCoust { get; set; }

        /// <summary>
        /// Дата платежа
        /// </summary>
        public DateTime PayloadDate { get; set; }
        public string PayloadDateStr { get; set; }


        /// <summary>
        /// Кол-во дней до оплаты
        /// </summary>
        public int PaydayCount { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public decimal PayloadCoust { get; set; }

        /// <summary>
        /// Доля в %
        /// </summary>
        public decimal ShareValue { get; set; }


    }

    public class CompanyForecastCost
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public double PaymentCoust { get; set; }


    }

    public class CompanySalesForecastModelForm
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long companyCode { get; set; }

        /// <summary>
        /// Планируемая заработанная сумма
        /// </summary>
        public decimal forecastClaim { get; set; }

        /// <summary>
        /// Планируемая дата расчёта
        /// </summary>
        public DateTime plannedDate { get; set; }

    }


    public class PaymentList
    {
        public List<CompanySales> sales { get; set; }
        public List<ShareValueVariant> sharesValue { get; set; }
        public class CompanySales
        {
            /// <summary>
            /// Код компании
            /// </summary>
            public long CompanyCode { get; set; }

            public List<PaymentShare> paymentShare { get; set; }
            public List<PaymentMoney> paymentMoney { get; set; }
            public List<ShareValueVariant> sharesValue { get; set; }
        }
    }

    public class CS
    {
        public List<CompanySalesForecastModelForm> sales { get; set; }
    }
    public class CS2
    {
        //public List<CompanySalesForecastModelForm> sales { get; set; }
        public string sales { get; set; }
        public IFormFile file { get; set; }
    }

    public class CompStat
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }

        public decimal viruchka { get; set; }
        public decimal zadolzhenost { get; set; }
        public decimal finalSum { get; set; }
    }
    public class DOCS
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }

        public decimal viruchka { get; set; }
        public decimal zadolzhenost { get; set; }
        public decimal finalSum { get; set; }
    }
    public class FinalSPC
    {
        public decimal viruchka { get; set; }
        public decimal zadolzhenost { get; set; }
        public decimal finalSum { get; set; }
    }

    public class Sale
    {
        public int companyCode { get; set; }
        public long forecastClaim { get; set; }
        public DateTime plannedDate { get; set; }
    }

    public class Root
    {
        public List<CompanySalesForecastModelForm> sales { get; set; }
        public string file { get; set; }

        public DateTime? fromRangeDate { get; set; }
        public DateTime? toRangeDate { get; set; }

    }

    public class RangeDate
    {
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }

    }

    public class RepForm
    {
        public string companyCode { get; set; }
        public string companyName { get; set; }
        public string dateRep { get; set; }
        public string coustRep { get; set; }


    }
    public class FinalReport
    {
        public List<RepForm> repZdlzh { get; set; }
        public string repZdlzhSum { get; set; }
        public List<RepForm> repVirch { get; set; }
        public string repVirchSum { get; set; }
        public List<RepForm> repSum { get; set; }
        public string repSumSum { get; set; }
        public string rangeDateFrom { get; set; }
        public string rangeDateTo { get; set; }
    }
}
