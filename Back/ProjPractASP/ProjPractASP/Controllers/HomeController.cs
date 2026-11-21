using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using ProjPractASP.Data;
using ProjPractASP.Migrations;
using ProjPractASP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using Newtonsoft.Json;
using static ProjPractASP.Model.PaymentList;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjPractASP.Controllers
{
    //[Authorize]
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

        //Методы, которые взаимодействуют постоянно с базой данных (добавление, изменение, удаление) и выводят данные
        #region - Primaty methods -

            #region - Company Place -

            [HttpGet("CompanyView")]
            public List<CompanyVariant> GetCompanys()
            {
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

            [HttpDelete("CompanyDelete{id}")]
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

            [HttpGet("CompanyLoad{id}")]
            public CompanyVariant GetCompany(int id)
            {
                var data = _context.Company.FirstOrDefault(x => x.Id == id);

                return data;
            }

            [HttpPatch("CompanyEdit")]
            public IActionResult Patch([FromBody] CompanyEditDto model)
            {
                var variant = _context.Company.FirstOrDefault(x => x.Id == model.Id);

                if (variant == null)
                    return NotFound();

                variant.CompanyCode = model.CompanyCode;
                variant.CompanyName = model.CompanyName;


                _context.Company.Update(variant);
                _context.SaveChanges();

                return new JsonResult(variant);
            }



            [HttpPut("DiplicateCompany{id}")]
            public CompanyVariant DiplicateCompany(int id)
            {

                var oldVariant = _context.Company.FirstOrDefault(x => x.Id == id);
                if (oldVariant == null) return null;
                var variant = new CompanyVariant()
                {
                    CompanyCode = oldVariant.CompanyCode,
                    CompanyName = oldVariant.CompanyName,
                };
                _context.Company.Add(variant);
                _context.SaveChanges();
                return variant;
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
                    CompanyCode = model.CompanyCode,
                    ClientCompanyCode = model.ClientCompanyCode,
                    DocumentCode = rnd.Next(10000000, 999999999),
                    IsDocumentPayment = model.IsDocumentPayment,
                    TermsOfPayment = model.TermsOfPayment,
                    PaymentCoust = model.PaymentCoust,
                    DocumentData = model.DocumentData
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

                //if (variant.IsDocumentPayment == true)
                //{
                //    var listVar = _context.Variants.ToList().FindAll(x => x.ClientCompanyCode == variant.ClientCompanyCode);
                //    for (int i = 0; i < listVar.Count; i++)
                //    {
                //        _context.Variants.Remove(listVar[i]);
                //    }
                //    _context.SaveChanges();
                //}
                //else
                //{
                //    _context.Variants.Remove(variant);
                //    _context.SaveChanges();
                //}
                _context.Variants.Remove(variant);
                _context.SaveChanges();


                return Ok();
            }

            [HttpDelete("ClearVariants")]
            public IActionResult ClearVariants()
            {

                _context.Variants.RemoveRange(_context.Variants);
                _context.Company.RemoveRange(_context.Company);
                _context.SaveChanges();


                return Ok();
            }

            [HttpPut("DiplicateVariant{id}")]
            public Variant Diplicate(int id)
            {

                var oldVariant = _context.Variants.FirstOrDefault(x => x.Id == id);
                if (oldVariant == null) return null;
                Random rnd = new Random();
                var variant = new Variant()
                {
                    CompanyCode = oldVariant.CompanyCode,
                    ClientCompanyCode = oldVariant.ClientCompanyCode,
                    DocumentCode = oldVariant.DocumentCode,
                    IsDocumentPayment = oldVariant.IsDocumentPayment,
                    TermsOfPayment = oldVariant.TermsOfPayment,
                    PaymentCoust = oldVariant.PaymentCoust,
                    DocumentData = oldVariant.DocumentData
                };
                _context.Variants.Add(variant);
                _context.SaveChanges();
                return variant;
            }

            [HttpGet("{id}")]
            public Variant Get(int id)
            {
                var data = _context.Variants.FirstOrDefault(x => x.Id == id);

                return data;
            }

            [HttpPatch]
            public IActionResult Patch([FromBody] VariantEditDto model)
            {
                var variant = _context.Variants.FirstOrDefault(x => x.Id == model.Id);

                if (variant == null)
                    return NotFound();

                var cathegotysz = _context.Company.FirstOrDefault(x => x.CompanyCode == model.CompanyCode);

                variant.CompanyCode = model.CompanyCode;
                variant.ClientCompanyCode = model.ClientCompanyCode;
                //variant.DocumentCode = model.DocumentCode;
                //variant.IsDocumentPayment = model.IsDocumentPayment;
                variant.TermsOfPayment = model.TermsOfPayment;
                variant.PaymentCoust = model.PaymentCoust;
                //variant.DocumentData = model.DocumentData;


                //variant.CompanyCode = model.CompanyCode,
                //variant.ClientCompanyCode = model.ClientCompanyCode,
                //variant.DocumentCode = rnd.Next(10000000, 999999999),
                //variant.IsDocumentPayment = model.IsDocumentPayment,
                //variant.TermsOfPayment = model.TermsOfPayment,
                //variant.PaymentCoust = model.PaymentCoust,
                //variant.DocumentData = model.DocumentData


                _context.Variants.Update(variant);
                _context.SaveChanges();

                return new JsonResult(variant);
            }

        #endregion - Primaty methods -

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

        private List<VariantPayment> PaymentsPerClients(long client, bool debtOpmnt)
        {
            //client = 574563;
            List<VariantPayment> results = new();
            List<Variant> billList = _context.Variants.ToList()
                .FindAll(x => x.ClientCompanyCode == client)
                .FindAll(x => x.IsDocumentPayment == true);

            List<Variant> paymentList = _context.Variants.ToList()
                .FindAll(x => x.ClientCompanyCode == client)
                .FindAll(x => x.IsDocumentPayment == false);


            paymentList.ForEach(x => x.Balance = (decimal)x.PaymentCoust);
            billList.ForEach(x => x.Balance = (decimal)x.PaymentCoust);


            double lastRemainingAmount = 0;
            decimal carryOver = 0; // перенос переплаты
            bool isFirstUsed = false;

            var sortedPayments = paymentList.OrderBy(p => p.DocumentData).ToList();
            foreach (var invoice in billList)
            {
                List<Variant> usedPayments = new();
                //List<VariantPayment> resultList = new();

                if (invoice.TermsOfPayment == 20)
                {
                    isFirstUsed = false;
                }
                if (invoice.PaymentCoust == 10000)
                {
                    isFirstUsed = false;
                }
                decimal invoiceBalance = results.Count == 0 ? (decimal)invoice.PaymentCoust : (decimal)results[^1].RemainingAmount;
                decimal carr = results.Count != 0 ? (decimal)invoice.PaymentCoust : 0;
                Variant lastPayment;
                foreach (var payment in sortedPayments)
                {
                    if (usedPayments.Contains(payment)) continue;
                    lastPayment = payment;
                    invoiceBalance = payment.Balance != 0 ? invoiceBalance : (decimal)invoice.PaymentCoust;
                    decimal allocation = 0;
                    if (payment.Balance == 0)
                    {
                        allocation = -(Math.Min(-invoiceBalance, payment.Balance));
                    }
                    else
                    {
                        allocation = Math.Min(invoiceBalance, payment.Balance);
                    }
                    if (allocation == 0)
                    {
                        isFirstUsed = false;
                    }
                    invoiceBalance -= allocation;
                    payment.Balance -= allocation;
                    if (invoiceBalance == 0) invoiceBalance = payment.Balance;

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
                        DocumentCheckDataStr = invoice.DocumentData.ToString("dd.MM.yyyy"),
                        TermsOfPayment = invoice.TermsOfPayment,
                        DocumentPaymentNum = payment.DocumentCode,
                        DocumentPaymentData = payment.DocumentData,
                        DocumentPaymentDataStr = payment.DocumentData.ToString("dd.MM.yyyy"),
                        PaydayCount = (payment.DocumentData.Date - invoice.DocumentData.Date).Days,
                        CheckCoust = invoice.PaymentCoust,
                        PaymentCoust = payment.PaymentCoust,
                        PaymentToInvoiceAmount = (double)allocation,
                        RemainingAmount = (double)invoiceBalance
                    };
                    usedPayments.Add(payment);
                    results.Add(lst);
                    if (invoiceBalance <= 0) break;
                }

            }

            List<PaymentRun> resultd = new();
            List<Variant> billLists = _context.Variants.ToList()
            .FindAll(x => x.ClientCompanyCode == client);

            decimal runningBalance = 0;
            foreach (var operations in billLists.OrderBy(p => p.DocumentData))
            {
                if (!operations.IsDocumentPayment)
                {
                    runningBalance += (decimal)operations.PaymentCoust;
                }
                else
                {
                    runningBalance -= (decimal)operations.PaymentCoust;
                }

                var v = new PaymentRun
                {
                    invoice = (decimal)operations.PaymentCoust,
                    balance = runningBalance,
                    isPayment = (!operations.IsDocumentPayment)
                };
                resultd.Add(v);
            }
            resultd = resultd.FindAll(x => x.isPayment == false);
            if (resultd.Count == results.Count)
            {
                for (int i = 0; i < results.Count; i++)
                {
                    results[i].PaymentToInvoiceAmount = (double)resultd[i].invoice;
                    results[i].RemainingAmount = (double)resultd[i].balance;
                }
            }

            if (debtOpmnt)
            {
                List<VariantPayment> result = new();
                if (results.Count != 0)
                {
                    if (results.Last().RemainingAmount != 0)
                    {
                        result.Add(results.Last());

                        result.ForEach(x =>
                        {
                            x.DescriptionDebt = (x.RemainingAmount > 0) ? "Долг" : "Переплата";
                            x.RemainingAmount = (x.RemainingAmount > 0) ? x.RemainingAmount : -x.RemainingAmount;
                        });

                        return result;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }


            }

            return results;
        }

        [HttpPost("UploadFromXlsxFile")]
        public async Task<IActionResult> UploadExcelFile(IFormFile file, [FromQuery] bool clear)
        {
            // Валидация файла
            if (file == null || file.Length == 0)
            {
                return BadRequest("Файл не был передан или он пустой.");
            }
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".xlsx" && extension != ".xls")
            {
                return BadRequest("Неподдерживаемый формат файла. Разрешены только .xlsx и .xls");
            }

            try
            {
                // Установка контекста лицензии для EPPlus (обязательно для версии 5+)
                ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization"); //This will also set the Company property to the organization name provided in the argument.
                using (var package = new ExcelPackage(new FileInfo("MyWorkbook.xlsx")))
                {

                }


                List<VariantHome> uploadData = new List<VariantHome>();
                // Читаем файл прямо из потока в памяти
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var package = new ExcelPackage(stream))
                    {
                        // Берем первый лист
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        if (worksheet == null)
                        {
                            return BadRequest("В файле отсутствует рабочий лист.");
                        }

                        int rowCount = worksheet.Dimension.Rows;
                        int colCount = worksheet.Dimension.Columns;
                        int ind = 0;
                        // Пример чтения данных (начиная со 2-й строки, так как 1-я — заголовки)
                        for (int row = 2; row <= rowCount; row++)
                        {
                            // Читаем ячейки. Пример структуры на основе вашего TestData:
                            // 1-я колонка: Филиал код, 2-я: Название, 3-я: Код клиента...
                            var branchCode = worksheet.Cells[row, 1].Value?.ToString();
                            var branchName = worksheet.Cells[row, 2].Value?.ToString();
                            var clientCode = worksheet.Cells[row, 3].Value?.ToString();
                            var docNumber = worksheet.Cells[row, 4].Value?.ToString();
                            var docDate = worksheet.Cells[row, 5].Value?.ToString();
                            var docType = worksheet.Cells[row, 6].Value?.ToString();
                            var PaymentRule = worksheet.Cells[row, 7].Value?.ToString();
                            var amount = worksheet.Cells[row, 8].Value?.ToString();
                            if (DateTime.TryParse(docDate, out DateTime result))
                            {
                                result = DateTime.Parse(docDate);
                            }
                            else
                            {
                                result = DateTime.FromBinary(4041111404);
                            }
                            uploadData.Add(new VariantHome
                            {
                                Id = ind,
                                CompanyCode = branchCode != null ? int.Parse(branchCode) : 404,
                                CompanyName = branchName != null ? branchName : "Ошибочная компания",
                                ClientCompanyCode = clientCode != null ? long.Parse(clientCode) : 404,
                                DocumentCode = docNumber != null ? long.Parse(docNumber) : 404,
                                DocumentData = result,
                                DocumentPayment = docType != null ? docType : "Счёт",
                                TermsOfPayment = PaymentRule != null ? int.Parse(PaymentRule) : 0,
                                PaymentCoust = amount != null ? double.Parse(amount) : 404,
                            });
                            // Здесь ваша логика: валидация данных, сохранение в базу данных (Entity Framework) и т.д.
                            // Console.WriteLine($"Строка {row}: {branchName} - {amount}");
                        }
                    }
                }
                ReworkingData(uploadData, clear);
                return Ok(uploadData);
                //return Ok(new { message = "Файл успешно обработан на сервере!" });
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }
        }

        private void ReworkingData(List<VariantHome> data, bool isClear)
        {
            if (data == null) return;
            if (isClear)
            {
                List<CompanyVariant> companyVariants = new List<CompanyVariant>();
                ClearVariants();
                for (int i = 0; i < data.Count; i++)
                {
                    Put(new VariantAddDto
                    {
                        CompanyCode = data[i].CompanyCode,
                        ClientCompanyCode = data[i].ClientCompanyCode,
                        DocumentCode = data[i].DocumentCode,
                        IsDocumentPayment = data[i].DocumentPayment == "Счет",
                        TermsOfPayment = data[i].TermsOfPayment,
                        DocumentData = data[i].DocumentData,
                        PaymentCoust = data[i].PaymentCoust
                    });
                }
                var l = data.DistinctBy(u => u.CompanyCode);
                for (int i = 0; i < l.ToList().Count; i++)
                {
                    PutCompany(new CompanyAddDto
                    {
                        CompanyCode = l.ToList()[i].CompanyCode,
                        CompanyName = l.ToList()[i].CompanyName,
                    });
                }

            }
            else
            {
                for (int i = 0; i < data.Count; i++)
                {
                    Put(new VariantAddDto
                    {
                        CompanyCode = data[i].CompanyCode,
                        ClientCompanyCode = data[i].ClientCompanyCode,
                        DocumentCode = data[i].DocumentCode,
                        IsDocumentPayment = data[i].DocumentPayment == "Счет",
                        TermsOfPayment = data[i].TermsOfPayment,
                        DocumentData = data[i].DocumentData,
                        PaymentCoust = data[i].PaymentCoust
                    });
                }
                var l = data.DistinctBy(u => u.CompanyCode);

                for (int i = 0; i < l.ToList().Count; i++)
                {
                    if (_context.Company.FirstOrDefault(m => m.CompanyCode == l.ToList()[i].CompanyCode) == null)
                    {
                        PutCompany(new CompanyAddDto
                        {
                            CompanyCode = l.ToList()[i].CompanyCode,
                            CompanyName = l.ToList()[i].CompanyName,
                        });
                    }
                }

            }
        }

        [HttpGet("GetPayment")]
        public List<VariantPayment> GetPayments()
        {
            var l = _context.Variants.ToList().DistinctBy(u => u.ClientCompanyCode).ToList();
            List<VariantPayment> a = new();
            for (int i = 0; i < l.Count; i++)
            {
                var c = PaymentsPerClients(l[i].ClientCompanyCode, false);
                var procVal = c.DistinctBy(x => x.TermsOfPayment).ToList();
                List<VariantPayment> b = new();
                for (int m = 0; m < procVal.Count; m++)
                {
                    List<VariantPayment> ab = new();
                    var tempVal = c.FindAll(x => x.TermsOfPayment == procVal[m].TermsOfPayment).ToList();
                    if (procVal[m].TermsOfPayment == 0)
                    {
                        int utr = 0;
                    }
                    double sumPayment = 0;
                    for (int j = 0; j < tempVal.Count; j++)
                    {
                        ab.Add(tempVal[j]);
                        sumPayment += tempVal[j].PaymentToInvoiceAmount;
                    }

                    for (int j = 0; j < ab.Count; j++)
                    {
                        ab[j].ShareValue = ab[j].PaymentToInvoiceAmount / sumPayment * 100;
                    }

                    a.AddRange(ab);

                }
            }

            //for (int i = 0; i < a.Count; i++)
            //{
            //    a[i].ShareValue
            //}

            return a;
        }


        [HttpGet("DebtorsOverpayment")]
        public List<VariantPayment> GetDebtorsOverpayment()
        {



            var l = _context.Variants.ToList().DistinctBy(u => u.ClientCompanyCode).ToList();
            List<VariantPayment> a = new();
            for (int i = 0; i < l.Count; i++)
            {
                var c = PaymentsPerClients(l[i].ClientCompanyCode, true);
                if (c == null) continue;
                List<VariantPayment> b = new();
                double sumPayment = 0;
                for (int j = 0; j < c.Count; j++)
                {
                    b.Add(c[j]);
                    sumPayment += c[j].PaymentToInvoiceAmount;
                }

                for (int j = 0; j < b.Count; j++)
                {
                    var shareVal = Math.Round(b[j].PaymentToInvoiceAmount / sumPayment * 100);
                    b[j].ShareValue = shareVal;
                    b[j].PaymentCoust = Math.Round(b[j].PaymentToInvoiceAmount * shareVal, 2);
                    //b[j].DocumentPaymentData = Math.Round(b[j].PaymentToInvoiceAmount * int.Parse(b[j].ShareValue), 2);
                }

                a.AddRange(b);
            }


            //for (int i = 0; i < a.Count; i++)
            //{
            //    var val = a[i];
            //    val.PaymentCoust = MathF.Round()
            //}
            //for (int i = 0; i < a.Count; i++)
            //{
            //    a[i].ShareValue
            //}

            return a;

        }



        [HttpPost("ForecastPaymentUploadExcelFile")]
        public async Task<IActionResult> ForecastPaymentUploadExcelFile(IFormFile file)
        {
            // Валидация файла
            if (file == null || file.Length == 0)
            {
                return BadRequest("Файл не был передан или он пустой.");
            }
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".xlsx" && extension != ".xls")
            {
                return BadRequest("Неподдерживаемый формат файла. Разрешены только .xlsx и .xls");
            }

            try
            {
                // Установка контекста лицензии для EPPlus (обязательно для версии 5+)
                ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization"); //This will also set the Company property to the organization name provided in the argument.
                using (var package = new ExcelPackage(new FileInfo("MyWorkbook.xlsx")))
                {

                }


                List<ForecastPaymentModel> uploadData = new List<ForecastPaymentModel>();
                // Читаем файл прямо из потока в памяти
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var package = new ExcelPackage(stream))
                    {
                        // Берем первый лист
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        if (worksheet == null)
                        {
                            return BadRequest("В файле отсутствует рабочий лист.");
                        }

                        int rowCount = worksheet.Dimension.Rows;
                        int colCount = worksheet.Dimension.Columns;
                        int ind = 0;
                        // Пример чтения данных (начиная со 2-й строки, так как 1-я — заголовки)
                        for (int row = 2; row <= rowCount; row++)
                        {
                            // Читаем ячейки. Пример структуры на основе вашего TestData:
                            // 1-я колонка: Филиал код, 2-я: Название, 3-я: Код клиента...
                            var branchCode = worksheet.Cells[row, 1].Value?.ToString();
                            //var branchName = worksheet.Cells[row, 2].Value?.ToString();
                            var clientCode = worksheet.Cells[row, 3].Value?.ToString();
                            var docNumber = worksheet.Cells[row, 4].Value?.ToString();
                            var docDate = worksheet.Cells[row, 5].Value?.ToString();
                            var docType = worksheet.Cells[row, 6].Value?.ToString();
                            var PaymentRule = worksheet.Cells[row, 7].Value?.ToString();
                            var amount = worksheet.Cells[row, 8].Value?.ToString();
                            var calculationDate = worksheet.Cells[3, 9].Value?.ToString();
                            if (DateTime.TryParse(docDate, out DateTime calculationDateResult))
                            {
                                calculationDateResult = DateTime.Parse(calculationDate);
                            }
                            else
                            {
                                calculationDateResult = DateTime.FromBinary(4041111404);
                            }
                            if (DateTime.TryParse(docDate, out DateTime result))
                            {
                                result = DateTime.Parse(docDate);
                            }
                            else
                            {
                                result = DateTime.FromBinary(4041111404);
                            }
                            var resultfind = _context.ShareCompanyVariants
                                    .Where(c => c.CompanyCode == int.Parse(branchCode) && c.TermsOfPayment == int.Parse(PaymentRule))
                                    .ToList();

                            var cName = _context.Company.FirstOrDefault(x => x.CompanyCode == int.Parse(branchCode));

                            if (!resultfind.Any())
                            {
                                uploadData.Add(new ForecastPaymentModel
                                {
                                    CompanyCode = branchCode != null ? int.Parse(branchCode) : 404,
                                    CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {int.Parse(branchCode)}" : cName.CompanyName,
                                    DocumentPaymentData = ValidateDateData(result, calculationDateResult),
                                    DocumentPaymentDataStr = ValidateDateData(result, calculationDateResult).ToString("dd.MM.yyyy"),
                                    PaymentCoust = (double)Math.Round(decimal.Parse(amount) * 1.00m, 2),
                                });
                                continue;
                            }

                            foreach (var coef in resultfind)
                            {
                                //перепутаны значения PaydayCount и ShareValue :)
                                //var shareVal = (decimal)coef.PaydayCount / 100m;
                                var shareVal = (decimal)coef.ShareValue / 100m;

                                //var paymentAmmount
                                uploadData.Add(new ForecastPaymentModel
                                {
                                    CompanyCode = branchCode != null ? int.Parse(branchCode) : 404,
                                    CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {int.Parse(branchCode)}" : cName.CompanyName,
                                    DocumentPaymentData = ValidateDateData(result, calculationDateResult),
                                    DocumentPaymentDataStr = ValidateDateData(result, calculationDateResult).ToString("dd.MM.yyyy"),
                                    PaymentCoust = (double)Math.Round(decimal.Parse(amount) * shareVal, 2),
                                    TermsOfPayment = coef.TermsOfPayment
                                });

                            }
                            //uploadData.Add(new ShareValueVariant
                            //{
                            //    Id = ind,
                            //    CompanyCode = branchCode != null ? int.Parse(branchCode) : 404,
                            //    TermsOfPayment = PaymentRule != null ? int.Parse(PaymentRule) : 0,
                            //    PaydayCount = amount != null ? long.Parse(amount) : 404,
                            //    ShareValue = amount != null ? double.Parse(amount) : 404,
                            //});
                            // Здесь ваша логика: валидация данных, сохранение в базу данных (Entity Framework) и т.д.
                            // Console.WriteLine($"Строка {row}: {branchName} - {amount}");
                        }
                    }
                }
                return Ok(uploadData);
                //return Ok(new { message = "Файл успешно обработан на сервере!" });
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }

        }

        [HttpPost("ForecastPaymentUploadExcelFileRevDate")]
        public async Task<IActionResult> ForecastPaymentUploadExcelFileRevDate(ExcelRevDateModel data)
        {
            // Валидация файла
            if (data.file == null || data.file.Length == 0)
            {
                return BadRequest("Файл не был передан или он пустой.");
            }
            var extension = Path.GetExtension(data.file.FileName).ToLower();
            if (extension != ".xlsx" && extension != ".xls")
            {
                return BadRequest("Неподдерживаемый формат файла. Разрешены только .xlsx и .xls");
            }

            try
            {
                // Установка контекста лицензии для EPPlus (обязательно для версии 5+)
                ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization"); //This will also set the Company property to the organization name provided in the argument.
                using (var package = new ExcelPackage(new FileInfo("MyWorkbook.xlsx")))
                {

                }


                List<ForecastPaymentModel> uploadData = new List<ForecastPaymentModel>();
                // Читаем файл прямо из потока в памяти
                using (var stream = new MemoryStream())
                {
                    await data.file.CopyToAsync(stream);

                    using (var package = new ExcelPackage(stream))
                    {
                        // Берем первый лист
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        if (worksheet == null)
                        {
                            return BadRequest("В файле отсутствует рабочий лист.");
                        }

                        int rowCount = worksheet.Dimension.Rows;
                        int colCount = worksheet.Dimension.Columns;
                        int ind = 0;
                        // Пример чтения данных (начиная со 2-й строки, так как 1-я — заголовки)
                        for (int row = 2; row <= rowCount; row++)
                        {
                            // Читаем ячейки. Пример структуры на основе вашего TestData:
                            // 1-я колонка: Филиал код, 2-я: Название, 3-я: Код клиента...
                            var branchCode = worksheet.Cells[row, 1].Value?.ToString();
                            //var branchName = worksheet.Cells[row, 2].Value?.ToString();
                            var clientCode = worksheet.Cells[row, 3].Value?.ToString();
                            var docNumber = worksheet.Cells[row, 4].Value?.ToString();
                            var docDate = worksheet.Cells[row, 5].Value?.ToString();
                            var docType = worksheet.Cells[row, 6].Value?.ToString();
                            var PaymentRule = worksheet.Cells[row, 7].Value?.ToString();
                            var amount = worksheet.Cells[row, 8].Value?.ToString();
                            var calculationDate = worksheet.Cells[3, 9].Value?.ToString();
                            if (DateTime.TryParse(docDate, out DateTime calculationDateResult))
                            {
                                calculationDateResult = DateTime.Parse(calculationDate);
                            }
                            else
                            {
                                calculationDateResult = DateTime.FromBinary(4041111404);
                            }
                            if (DateTime.TryParse(docDate, out DateTime result))
                            {
                                result = DateTime.Parse(docDate);
                            }
                            else
                            {
                                result = DateTime.FromBinary(4041111404);
                            }
                            var resultfind = _context.ShareCompanyVariants
                                    .Where(c => c.CompanyCode == int.Parse(branchCode) && c.TermsOfPayment == int.Parse(PaymentRule))
                                    .ToList();

                            var cName = _context.Company.FirstOrDefault(x => x.CompanyCode == int.Parse(branchCode));

                            if (!resultfind.Any())
                            {
                                uploadData.Add(new ForecastPaymentModel
                                {
                                    CompanyCode = branchCode != null ? int.Parse(branchCode) : 404,
                                    CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {int.Parse(branchCode)}" : cName.CompanyName,
                                    DocumentPaymentData = ValidateDateData(result, calculationDateResult),
                                    PaymentCoust = (double)Math.Round(decimal.Parse(amount) * 1.00m, 2),
                                });
                                continue;
                            }

                            foreach (var coef in resultfind)
                            {
                                //перепутаны значения PaydayCount и ShareValue :)
                                //var shareVal = (decimal)coef.PaydayCount / 100m;
                                var shareVal = (decimal)coef.ShareValue / 100m;

                                //var paymentAmmount
                                uploadData.Add(new ForecastPaymentModel
                                {
                                    CompanyCode = branchCode != null ? int.Parse(branchCode) : 404,
                                    CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {int.Parse(branchCode)}" : cName.CompanyName,
                                    DocumentPaymentData = ValidateDateData(result, calculationDateResult),
                                    PaymentCoust = (double)Math.Round(decimal.Parse(amount) * shareVal, 2),
                                    TermsOfPayment = coef.TermsOfPayment
                                });

                            }
                            //uploadData.Add(new ShareValueVariant
                            //{
                            //    Id = ind,
                            //    CompanyCode = branchCode != null ? int.Parse(branchCode) : 404,
                            //    TermsOfPayment = PaymentRule != null ? int.Parse(PaymentRule) : 0,
                            //    PaydayCount = amount != null ? long.Parse(amount) : 404,
                            //    ShareValue = amount != null ? double.Parse(amount) : 404,
                            //});
                            // Здесь ваша логика: валидация данных, сохранение в базу данных (Entity Framework) и т.д.
                            // Console.WriteLine($"Строка {row}: {branchName} - {amount}");
                        }
                    }
                }
                uploadData = uploadData.Where(x=> x.DocumentPaymentData >= data.startDate && x.DocumentPaymentData <= data.endDate).ToList();
                //if (uploadData.Count > 0)
                //{
                //    return Ok(uploadData);

                //}
                //else
                //{
                //    return StatusCode(200, $"Массив пуст, попробуйте другой диапозон дат (или выключите ограничитель)");
                //}
                return Ok(uploadData);

                //return Ok(new { message = "Файл успешно обработан на сервере!" });
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
            }

        }

        /// <summary>
        /// Ищет близкий к требуемой дате рабочий день
        /// </summary>
        /// <param name="estimDate">Текущая дата</param>
        /// <param name="calculationDate">Требуемая дата</param>
        /// <returns>Дату рабочего дня</returns>
        private DateTime ValidateDateData(DateTime estimDate, DateTime calculationDate)
        {
            DateTime targetDate = calculationDate;
            if (estimDate <= calculationDate)
            {
                targetDate = targetDate.AddDays(1);
            }


            if (BooleanWorkingDay(targetDate))
            {
                while (BooleanWorkingDay(targetDate))
                {
                    targetDate = targetDate.AddDays(-1);
                }
                if (targetDate.DayOfWeek == DayOfWeek.Saturday)
                {
                    targetDate = targetDate.AddDays(-1);
                }
                else if (targetDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    targetDate = targetDate.AddDays(-2);
                }
                return targetDate;
            }
            else
            {
                if (targetDate.DayOfWeek == DayOfWeek.Saturday)
                {
                    targetDate = targetDate.AddDays(-1);
                }
                else if (targetDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    targetDate = targetDate.AddDays(-2);
                }
                return targetDate;
            }
        }

        [HttpPost("ClaimedForecastPayment")]
        public async Task<IActionResult> ClaimedForecastPayment([FromBody] CS cS)
        {
            var sda = RecalculateShare();
            var data = PaymentShare(cS.sales, sda, false);


            return Ok(data.Result);
        }

        [HttpPost("ClaimedForecastPaymentFinCount")]
        public async Task<IActionResult> ClaimedForecastPaymentFinCount(CS2 cS)
        {
            var sda = RecalculateShare();


            var ds = System.Text.Json.JsonSerializer.Deserialize<Root>(cS.sales);

            RangeDate rangeDate = new RangeDate { fromDate = ds.fromRangeDate.Value.AddDays(1), toDate = ds.toRangeDate.Value.AddDays(1) };
            
            var data = await PaymentShare(ds.sales, sda, true, cS.file, rangeDate);
            return (data);
        }



        private List<ShareValueVariant> RecalculateShare()
        {
            var payments = GetPayments();

            List<ShareValueVariant> sharePayments = new List<ShareValueVariant>();
            foreach (var pay in payments)
            {
                sharePayments.Add(new ShareValueVariant
                {
                    CompanyCode = pay.CompanyCode,
                    TermsOfPayment = pay.TermsOfPayment,
                    //PaydayCount = pay.PaydayCount < 0 ? 0 : pay.PaydayCount,
                    PaydayCount = pay.PaydayCount,
                    ShareValue = pay.ShareValue < 0 ? 0 : pay.ShareValue,
                });
            }
            _context.ShareCompanyVariants.RemoveRange(_context.ShareCompanyVariants);
            _context.ShareCompanyVariants.AddRange(sharePayments);
            _context.SaveChanges();
            return sharePayments;
        }

        /// <summary>
        /// Определение доли каждого условия платежа в продажах филиала
        /// </summary>
        /// <param name="tablesPS">Таблица с исходными данными</param>
        /// <returns></returns>
        private async Task<IActionResult> PaymentShare(List<CompanySalesForecastModelForm> salesForecastModelForms, List<ShareValueVariant> sharePayments, bool count, IFormFile? file = null, RangeDate? rangeDate = null)
        {
            var payments = GetPayments();
            //var payments = _context.ShareCompanyVariants.ToList();
            var l = _context.Variants.ToList();
            List<VariantHome> tablesPS = new();
            for (int i = 0; i < l.Count; i++)
            {
                var cName = _context.Company.FirstOrDefault(x => x.CompanyCode == l[i].CompanyCode);
                tablesPS.Add(new VariantHome
                {
                    Id = l[i].Id,
                    CompanyCode = l[i].CompanyCode,
                    CompanyName = cName == null ? $"company:<NULL>\nCompanyCone: {l[i].CompanyCode}" : cName.CompanyName,
                    ClientCompanyCode = l[i].ClientCompanyCode,
                    DocumentCode = l[i].DocumentCode,
                    DocumentData = l[i].DocumentData,
                    DocumentPayment = l[i].IsDocumentPayment ? "Счет" : "Платеж",
                    TermsOfPayment = l[i].TermsOfPayment,
                    PaymentCoust = l[i].PaymentCoust,
                });
            }
            var companyList = tablesPS.DistinctBy(u => u.CompanyCode);
            var coefList = tablesPS.DistinctBy(u => new { u.TermsOfPayment, u.CompanyCode });

            //если правда - у каждой компании свой счёт. Если ложь - счёт общий
            bool indivCompanyMoney = true;
            bool noDipAllDat = false;



            if (indivCompanyMoney)
            {



                List<CompanyForecastCost> forecastCosts = new List<CompanyForecastCost>();

                for (int i = 0; i < tablesPS.Count; i++)
                {
                    if (tablesPS[i].DocumentPayment == "Счет")
                    {
                        if (forecastCosts.FirstOrDefault(x => x.CompanyCode == tablesPS[i].CompanyCode) == null)
                        {
                            forecastCosts.Add(new CompanyForecastCost { CompanyCode = tablesPS[i].CompanyCode, PaymentCoust = 0 });
                        }
                        forecastCosts.FirstOrDefault(x => x.CompanyCode == tablesPS[i].CompanyCode).PaymentCoust += tablesPS[i].PaymentCoust;
                    }
                }
                decimal checkMPast = 0;
                decimal checkMNow = 0;
                decimal checkDPast = 0;
                decimal checkDNow = 0;

                List<CompanySales> companies = new List<CompanySales>();
                foreach (var salesVal in salesForecastModelForms)
                {
                    var companyCode = salesVal.companyCode;
                    var forecastClaim = salesVal.forecastClaim;
                    var dateTime = salesVal.plannedDate;
                    List <PaymentShare> paymentShare = new List<PaymentShare>();

                    if (companyCode != -1)
                    {
                        coefList = coefList.Where(u => u.CompanyCode == companyCode).ToList();
                    }


                    for (int i = 0; i < coefList.ToList().Count; i++)
                    {
                        var valList = tablesPS.Where(u => u.DocumentPayment == "Счет" && u.TermsOfPayment == coefList.ToList()[i].TermsOfPayment && u.CompanyCode == coefList.ToList()[i].CompanyCode);
                        double shareVal = 0;
                        foreach (var val in valList)
                        {
                            shareVal += val.PaymentCoust;
                        }
                        var sv = (decimal)(shareVal / (forecastCosts.FirstOrDefault(x => x.CompanyCode == coefList.ToList()[i].CompanyCode).PaymentCoust));
                        //checkNow += Math.Round(forecastClaim * sv, MidpointRounding.AwayFromZero);
                        checkDPast += forecastClaim * sv;
                        paymentShare.Add(new PaymentShare
                        {
                            CompanyCode = coefList.ToList()[i].CompanyCode,
                            CompanyName = coefList.ToList()[i].CompanyName,
                            TermsOfPayment = coefList.ToList()[i].TermsOfPayment,
                            ShareValue = sv * 100,
                            PaymentCoust = Math.Round(forecastClaim * sv, MidpointRounding.AwayFromZero),
                            PaymentDate = new DateTime(dateTime.Year, dateTime.Month, 1),
                            PaymentDateStr = new DateTime(dateTime.Year, dateTime.Month, 1).ToString("dd.MM.yyyy"),
                        });
                    }


                    int workingDay = 23;
                    bool flatMoney = true;
                    bool compact = false;
                    List<PaymentMoney> paymentMoney = new List<PaymentMoney>();

                    if (flatMoney)
                    {

                        if (!compact)
                        {
                            for (int i = 0; i < paymentShare.Count; i++)
                            {
                                decimal vala = 0;
                                for (int j = 0; j < workingDay; j++)
                                {
                                    var paymentsFiltered = payments.Where(x => x.CompanyCode == paymentShare[i].CompanyCode && x.TermsOfPayment == paymentShare[i].TermsOfPayment).ToList();

                                    for (int z = 0; z < paymentsFiltered.Count; z++)
                                    {
                                        var dt = new DateTime(dateTime.Year, dateTime.Month, j+1);
                                        //var dtCalc = new DateTime(dateTime.Year, dateTime.Month, j);
                                        if (dt.DayOfWeek != DayOfWeek.Sunday || dt.DayOfWeek != DayOfWeek.Saturday)
                                        {
                                            var ads = paymentShare[i].PaymentCoust / workingDay * ((decimal)paymentsFiltered[z].ShareValue / 100);
                                            checkMPast += paymentShare[i].PaymentCoust / workingDay;
                                            vala += ads;
                                            paymentMoney.Add(new PaymentMoney
                                            {
                                                CompanyCode = paymentShare[i].CompanyCode,
                                                CompanyName = paymentShare[i].CompanyName,
                                                PaymentDate = dt,
                                                PaymentDateStr = dt.ToString("dd.MM.yyyy"),
                                                TermsOfPayment = paymentShare[i].TermsOfPayment,
                                                PaymentCoust = Math.Round(paymentShare[i].PaymentCoust / workingDay, MidpointRounding.AwayFromZero),
                                                PayloadDate = ValidateDateData(dt, dt.AddDays(paymentsFiltered[z].PaydayCount).Date),
                                                PayloadDateStr = ValidateDateData(dt, dt.AddDays(paymentsFiltered[z].PaydayCount).Date).ToString("dd.MM.yyyy"),
                                                PayloadCoust = Math.Round(paymentShare[i].PaymentCoust / workingDay * ((decimal)paymentsFiltered[z].ShareValue / 100), MidpointRounding.AwayFromZero),
                                                PaydayCount = (int)paymentsFiltered[z].PaydayCount,
                                                ShareValue = (decimal)paymentsFiltered[z].ShareValue,
                                            });

                                        }
                                    }

                                }
                                paymentShare[i].PaymentCheckCoust = vala;
                                //checkMNow += vala;
                            }

                            string f = "dsf";

                        }

                    }


                    CompanySales sales = new CompanySales
                    {
                        CompanyCode = companyCode,
                        paymentMoney = paymentMoney,
                        paymentShare = paymentShare,
                        sharesValue = sharePayments
                    };
                    companies.Add(sales);
                }
                if (count && file != null)
                {
                    List<CompStat> compStats = new List<CompStat>();
                    var forecast = await ForecastPaymentUploadExcelFile(file);
                    //var okResult = JsonConvert.SerializeObject(forecast.);
                    string so = "";
                    if (forecast is ObjectResult objectResult)
                    {
                        // 2. Извлекаем свойство Value и сериализуем его через Newtonsoft.Json
                        so = JsonConvert.SerializeObject(objectResult.Value);

                    }
                    else if (forecast is JsonResult jsonResult)
                    {
                        so = JsonConvert.SerializeObject(jsonResult.Value);
                    }

                    var DO = System.Text.Json.JsonSerializer.Deserialize<List<ForecastPaymentModel>>(so);
                    FinalReport finalReport = new FinalReport();

                    foreach (var dat in companies)
                    {
                        decimal vchk = 0;
                        decimal zdzhst = 0;
                        decimal fs = 0;
                        for (int i = 0; i < dat.paymentMoney.Count; i++)
                        {
                            vchk += dat.paymentMoney[i].PayloadCoust;
                            
                        
                        }
                        zdzhst = (decimal)DO.Sum(x => x.PaymentCoust);
                        fs = vchk + zdzhst;
                        var cName = $"{_context.Company.FirstOrDefault(x => x.CompanyCode == dat.CompanyCode)?.CompanyName}";
                        compStats.Add(new CompStat
                        {
                            CompanyCode = dat.CompanyCode,
                            CompanyName = cName,
                            viruchka = vchk,
                            zadolzhenost = zdzhst,
                            finalSum = fs
                        });
                        if (rangeDate != null)
                        {

                            var countDay = (rangeDate?.toDate - rangeDate?.fromDate).Value.Days;
                            var currentDay = rangeDate.fromDate;
                            DateTime df = new DateTime(2003, 01, 18);
                            List<RepForm> zdlzh = new();
                            List<RepForm> viruchka = new();
                            List<RepForm> listSum = new();

                            var zdSum = DO
                                .GroupBy(t => t.DocumentPaymentData.Date)
                                .Select(g => new
                                {
                                    TargetDate = g.Key,
                                    TotalSum = g.Sum(x => x.PaymentCoust)
                                })
                                .ToList();
                            var virWhere = dat.paymentMoney.Where(x => x.PaymentDate.Date >= rangeDate.fromDate.Value.Date && x.PaymentDate.Date <= rangeDate.toDate.Value.Date).ToList();
                            var virSum = virWhere
                                .GroupBy(t => new { t.PayloadDate.Date})
                                .Select(g => new
                                {
                                    TargetDate = g.Key,
                                    TotalSum = g.Sum(x => x.PayloadCoust)
                                })
                                .ToList();


                            while (currentDay <= rangeDate.toDate)
                            {
                                var s = zdSum.FirstOrDefault(x => x.TargetDate.Date == currentDay.Value.Date);
                                var a = virSum.FirstOrDefault(x => x.TargetDate.Date == currentDay.Value.Date);
                                string ff = "0";
                                string vir = "0";
                                if (s != null)
                                {
                                    ff = s.TotalSum.ToString();
                                }
                                if (a != null)
                                {
                                    vir = a.TotalSum.ToString();
                                }
                                RepForm zdData = new RepForm { companyCode = dat.CompanyCode.ToString(), companyName = cName, dateRep = currentDay.Value.ToString("dd.MM.yyyy"), coustRep = ff };
                                RepForm virData = new RepForm { companyCode = dat.CompanyCode.ToString(), companyName = cName, dateRep = currentDay.Value.ToString("dd.MM.yyyy"), coustRep = vir };
                                zdlzh.Add(zdData);
                                viruchka.Add(virData);
                                currentDay = currentDay.Value.AddDays(1);
                            }

                            finalReport.rangeDateFrom = rangeDate.fromDate.Value.ToString("dd.MM.yyyy");
                            finalReport.rangeDateTo = rangeDate.toDate.Value.ToString("dd.MM.yyyy");
                            finalReport.repZdlzh = zdlzh;
                            finalReport.repZdlzhSum = zdlzh.Sum(x=> decimal.Parse(x.coustRep)).ToString();
                            finalReport.repVirch = viruchka;
                            finalReport.repVirchSum = viruchka.Sum(x=> decimal.Parse(x.coustRep)).ToString();

                            if (zdlzh.Count == viruchka.Count)
                            {
                                for (int r = 0; r < zdlzh.Count; r++)
                                {
                                    RepForm finS = new RepForm { companyCode = zdlzh[r].companyCode, companyName = zdlzh[r].companyName, dateRep = zdlzh[r].dateRep, coustRep = (decimal.Parse(zdlzh[r].coustRep) + decimal.Parse(viruchka[r].coustRep)).ToString()};

                                    listSum.Add(finS);
                                }
                                finalReport.repSum = listSum;
                                finalReport.repSumSum = listSum.Sum(x => decimal.Parse(x.coustRep)).ToString();
                            }

                        }
                    }

                    double forecastSum = DO.Sum(x => x.PaymentCoust);


                    FinalSPC finalSum = new FinalSPC { viruchka = compStats.Sum(x => x.viruchka), zadolzhenost = compStats.Sum(x => x.zadolzhenost), finalSum = compStats.Sum(x => x.finalSum) };
                    return Ok(new
                        {
                            cv = companies,
                            spc = compStats,
                            fs = finalSum,
                            fcsObj = DO,
                            fcssum = forecastSum,
                            finSum = finalReport,
                        });
                }
                else
                {
                    return Ok(companies);
                }



            }
            else
            {

                return Ok(coefList);
            }
        }

        //Методы, которые используются редко
        #region - Staff -

            /// <summary>
            /// Проверка даты на праздничный день
            /// </summary>
            /// <param name="date">Дата для сравнения</param>
            /// <returns>Если вводимая дата выпадает на праздничный день, то метод возвращает true. Иначе - false</returns>
            private bool BooleanWorkingDay(DateTime date)
            {
                List<DateTime> RFHolidays = new List<DateTime>
                {
                    //Новогодние праздники
                    new DateTime(date.Year, 12, 31),
                    new DateTime(date.Year, 1, 1),
                    new DateTime(date.Year, 1, 2),
                    new DateTime(date.Year, 1, 3),
                    new DateTime(date.Year, 1, 4),
                    new DateTime(date.Year, 1, 5),
                    new DateTime(date.Year, 1, 6),
                    new DateTime(date.Year, 1, 7),
                    new DateTime(date.Year, 1, 8),

                    //День защитника отечества
                    new DateTime(date.Year, 2, 23),
                
                    //Женский день
                    new DateTime(date.Year, 3, 8),

                    //Праздник труда
                    new DateTime(date.Year, 5, 1),

                    //День победы
                    new DateTime(date.Year, 5, 9),

                    //День России
                    new DateTime(date.Year, 6, 12),

                    //День народного единства
                    new DateTime(date.Year, 11, 4),
                };

                if (RFHolidays.FirstOrDefault(x => x == date).Date == date)
                {
                    return true;
                }
                else return false;
            }

        #endregion - Staff -



    }
}
