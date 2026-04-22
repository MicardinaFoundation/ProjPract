using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using ProjPractASP.Data;
using ProjPractASP.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjPractASP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly CalculationDbContext _context;
        public HomeController(ILogger<HomeController> logger, CalculationDbContext context)
        {
            _logger = logger;
            _context = context;
        }


        #region - Company Place -

        [HttpGet("CompanyView")]
        public List<CompanyVariant> GetCompanys()
        {
            //Variant a = new Variant();
            //a = _context.Variants.ToList();

            //for (int i = 0; i < d.Count; i++)
            //{
            //    d[i].IdChanged = i;
            //    _context.Cathegories.Update(d[i]);
            //    _context.SaveChanges();
            //}

            //a.Cathegory = d;


            return _context.Company.ToList();
        }

        [HttpPut("CompanyAdd")]
        public CompanyVariant PutCompany([FromBody] CompanyAddDto model)
        {

            var variant = new CompanyVariant()
            {
                CompanyName = model.CompanyName,
                CompanyCode = model.CompanyCode,
            };
            _context.Company.Add(variant);
            _context.SaveChanges();
            return variant;
        }

        [HttpDelete("CompanyDelete")]
        public IActionResult DeleteListCathegories(int id)
        {
            var variant = _context.Company.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.CompanyCode == -1)
                return NotFound();

            if (id <= 0 || _context.Company.ToList().Count <= 1) return NotFound();


            _context.Company.Remove(variant);
            _context.SaveChanges();

            return Ok();
        }


        #endregion



        [HttpGet]
        public List<Variant> Get()
        {
            return _context.Variants.ToList();
        }

        #region - Get view -

        [HttpGet("GetHome")]
        public List<VariantHome> GetHome()
        {
            var l = _context.Variants.ToList();
            List<VariantHome> a = new();
            for (int i = 0; i < l.Count; i++)
            {
                var cName = _context.Company.FirstOrDefault(x => x.CompanyCode == l[i].CompanyCode);
                a.Add(new VariantHome
                {
                    Id = l[i].Id,
                    CompanyCode = l[i].CompanyCode,
                    CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {l[i].CompanyCode}" : cName.CompanyName,
                    ClientCompanyCode = l[i].ClientCompanyCode,
                    DocumentCode = l[i].DocumentCode,
                    DocumentData = l[i].DocumentData,
                    DocumentPayment = l[i].IsDocumentPayment ? "Счёт" : "Платёж",
                    TermsOfPayment = l[i].TermsOfPayment,
                    PaymentCoust = l[i].PaymentCoust,
                });
            }
            return a;
        }

        private static int CalculateWorkingDays(DateTime startDate, DateTime endDate)
        {
            int days = 0;
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    days++;
                }
            }
            return days;
        }

        private List<VariantPayment> PaymentsPerClients(int client)
        {
            List<VariantPayment> results = new();
            List<Variant> billList = _context.Variants.ToList()
                .FindAll(x => x.ClientCompanyCode == client)
                .FindAll(x => x.IsDocumentPayment == true);

            List<Variant> paymentList = _context.Variants.ToList()
                .FindAll(x => x.ClientCompanyCode == client)
                .FindAll(x => x.IsDocumentPayment == false);


            double lastRemainingAmount = 0;
            double carryOver = 0; // перенос переплаты

            foreach (var invoice in billList)
            {
                //double prevAmount;
                var remainingAmount = invoice.PaymentCoust;
                double deposit = 0;
                List<Variant> usedPayments = new();
                List<VariantPayment> resultList = new();

                // Сортируем платежи по дате (от ранних к поздним)
                var sortedPayments = paymentList.OrderBy(p => p.DocumentData).ToList();
                foreach (var payment in sortedPayments)
                {
                    if (usedPayments.Contains(payment)) continue; // Пропускаем уже использованные платежи

                    //// Проверяем, относится ли платёж к данному счёту (по коду клиента и филиалу)
                    int daysToPayment;
                    var a = (invoice.DocumentData - payment.DocumentData).Days;
                    var b = (payment.DocumentData - invoice.DocumentData).Days;
                    // Рассчитываем количество дней до оплаты
                    if (a > b)
                    {
                        daysToPayment = (payment.DocumentData.Date - invoice.DocumentData.Date).Days;
                    }
                    else
                    {
                        daysToPayment = (invoice.DocumentData.Date - payment.DocumentData.Date).Days * -1;
                    }

                    double paymentAmount = payment.PaymentCoust - carryOver;

                    double applied = Math.Min(remainingAmount, paymentAmount);

                    if (carryOver > 0)
                    {
                        remainingAmount -= carryOver;   
                        carryOver = paymentAmount - applied;
                    }
                    else
                    {
                        remainingAmount -= paymentAmount;
                        carryOver = paymentAmount - applied;
                    }

                    var cName = _context.Company.FirstOrDefault(x => x.CompanyCode == payment.CompanyCode);

                    // Добавляем результат в список
                    var lst = new VariantPayment
                    {
                        Id = payment.Id,
                        CompanyCode = payment.CompanyCode,
                        CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {payment.CompanyCode}" : cName.CompanyName,
                        ClientCompanyCode = payment.ClientCompanyCode,
                        DocumentCheckNum = invoice.DocumentCode,
                        DocumentCheckData = invoice.DocumentData,
                        TermsOfPayment = invoice.TermsOfPayment,
                        DocumentPaymentNum = payment.DocumentCode,
                        DocumentPaymentData = payment.DocumentData,
                        PaydayCount = daysToPayment,
                        CheckCoust = invoice.PaymentCoust,
                        PaymentCoust = payment.PaymentCoust,
                        //PaymentToInvoiceAmount = remainingAmount == 0 ? payment.PaymentCoust : remainingAmount > 0 ? Math.Min(remainingAmount, payment.PaymentCoust) : payment.PaymentCoust + remainingAmount,
                        PaymentToInvoiceAmount = applied,
                        RemainingAmount = remainingAmount
                    };
                    results.Add(lst);

                    // Обновляем оставшуюся сумму по счёту
                    //remainingAmount -= payment.PaymentCoust;

                    //if (remainingAmount < 0) remainingAmount *=-1;
                    // Помечаем платёж как использованный
                    usedPayments.Add(payment);
                    resultList.Add(lst);

                    // Если счёт полностью оплачен, прерываем цикл
                    if (remainingAmount <= 0) break;

                }
                //foreach (var payment in sortedPayments)
                //{
                //    if (usedPayments.Contains(payment)) continue; // Пропускаем уже использованные платежи

                //    //// Проверяем, относится ли платёж к данному счёту (по коду клиента и филиалу)
                //    int daysToPayment;
                //    //if (payment.ClientCode == invoice.ClientCode && payment.BranchCode == invoice.BranchCode)
                //    var a = (invoice.DocumentData - payment.DocumentData).Days;
                //    var b = (payment.DocumentData - invoice.DocumentData).Days;
                //    //int daysToPayment = DateTime.Compare(invoice.DocumentData, payment.DocumentData);
                //    // Рассчитываем количество дней до оплаты
                //    if (a > b)
                //    {
                //        daysToPayment = (payment.DocumentData.Date - invoice.DocumentData.Date).Days;
                //    }
                //    else
                //    {
                //        daysToPayment = (invoice.DocumentData.Date - payment.DocumentData.Date).Days*-1;
                //    }


                //    // Определяем сумму платежа, которая относится к данному счёту
                //    double paymentToInvoiceAmount;

                //    if (b > 0)
                //    {
                //        if (billList.FindIndex(x => x == invoice) == 0)
                //        {
                //            paymentToInvoiceAmount = remainingAmount - payment.PaymentCoust;
                //        }
                //        else
                //        {
                //            paymentToInvoiceAmount = remainingAmount - Math.Min(remainingAmount, payment.PaymentCoust);
                //        }
                //        remainingAmount -= payment.PaymentCoust;
                //    }
                //    else
                //    {
                //        if (billList.FindIndex(x => x == invoice) == 0)
                //        {
                //            deposit = invoice.PaymentCoust;
                            
                //            paymentToInvoiceAmount = remainingAmount - payment.PaymentCoust;
                //        }
                //        else
                //        {
                //            if (deposit > 0)
                //            {
                //                paymentToInvoiceAmount = remainingAmount + payment.PaymentCoust;
                //            }
                //            paymentToInvoiceAmount = remainingAmount + payment.PaymentCoust;
                //        }
                //        //if (remainingAmount > 0)
                //        //{
                //        //}
                //        //else
                //        //{
                //        //    remainingAmount += payment.PaymentCoust;
                //        //}
                //        remainingAmount -= payment.PaymentCoust;
                //    }

                //    //if (paymentToInvoiceAmount < 0)
                //    //{
                //    //    paymentToInvoiceAmount += remainingAmount;
                //    //}

                //    var cName = _context.Company.FirstOrDefault(x => x.CompanyCode == payment.CompanyCode);
                //    double pina;
                //    if (remainingAmount < 0)
                //    {
                //        pina = 0;
                //    }
                //    else
                //    {
                //        pina = 0;
                //    }

                //    // Добавляем результат в список
                //    results.Add(new VariantPayment
                //    {
                //        Id = payment.Id,
                //        CompanyCode = payment.CompanyCode,
                //        CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {payment.CompanyCode}" : cName.CompanyName,
                //        ClientCompanyCode = payment.ClientCompanyCode,
                //        DocumentCheckNum = invoice.DocumentCode,
                //        DocumentCheckData = invoice.DocumentData,
                //        TermsOfPayment = invoice.TermsOfPayment,
                //        DocumentPaymentNum = payment.DocumentCode,
                //        DocumentPaymentData = payment.DocumentData,
                //        PaydayCount = daysToPayment,
                //        CheckCoust = invoice.PaymentCoust,
                //        PaymentCoust = payment.PaymentCoust,
                //        PaymentToInvoiceAmount = remainingAmount == 0 ? payment.PaymentCoust : remainingAmount > 0 ? Math.Min(remainingAmount, payment.PaymentCoust) : payment.PaymentCoust + remainingAmount,
                //        RemainingAmount = paymentToInvoiceAmount - pina
                //    });

                //    // Обновляем оставшуюся сумму по счёту
                //    //remainingAmount -= payment.PaymentCoust;

                //    //if (remainingAmount < 0) remainingAmount *=-1;
                //    // Помечаем платёж как использованный
                //    usedPayments.Add(payment);

                //    // Если счёт полностью оплачен, прерываем цикл
                //    if (remainingAmount <= 0) break;
                //}

            }

            return results;
        }


        [HttpGet("GetPayment")]
        public List<VariantPayment> GetPayments()
        {
            var l = _context.Variants.ToList().DistinctBy(u => u.ClientCompanyCode).ToList();
            List<VariantPayment> a = new();
            for (int i = 0; i < l.Count; i++)
            {
                var c = PaymentsPerClients(l[i].ClientCompanyCode);
                for (int j = 0; j < c.Count; j++)
                {
                    a.Add(c[j]);
                }
            }
            return a;
        }


        #endregion




        [HttpPut]
        public Variant Put([FromBody] VariantAddDto model)
        {
            var cathegotysz = _context.Company.FirstOrDefault(x => x.CompanyCode == model.CompanyCode);
            Random rnd = new Random();
            //int randomNumber = rnd.Next(1000000000, 1000000000);
            var variant = new Variant()
            {
                //GroupId = cathegotysz == null ? model.GroupId : cathegotysz.IdChanged,
                CompanyCode = cathegotysz == null ? model.CompanyCode : cathegotysz.CompanyCode,
                ClientCompanyCode = model.ClientCompanyCode,
                DocumentCode = rnd.Next(10000000, 999999999),
                IsDocumentPayment = model.IsDocumentPayment,
                TermsOfPayment = model.TermsOfPayment,
                PaymentCoust = model.PaymentCoust,
                DocumentData = DateTime.Now
            };
            _context.Variants.Add(variant);
            _context.SaveChanges();
            return variant;
        }


        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var variant = _context.Variants.FirstOrDefault(x => x.Id == id);

            if (variant == null)
                return NotFound();

            if (variant.IsDocumentPayment == true)
            {
                var listVar = _context.Variants.ToList().FindAll(x => x.ClientCompanyCode == variant.ClientCompanyCode);
                for (int i = 0; i < listVar.Count; i++)
                {
                    _context.Variants.Remove(listVar[i]);
                }
                _context.SaveChanges();
            }
            else
            {
                _context.Variants.Remove(variant);
                _context.SaveChanges();
            }


            return Ok();
        }


    }
}
