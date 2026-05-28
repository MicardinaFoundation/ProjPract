using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using ProjPractASP.Data;
using ProjPractASP.Migrations;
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
                    //var shareVal = applied / 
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
                        PaymentToInvoiceAmount = applied,
                        RemainingAmount = remainingAmount
                    };
                    results.Add(lst);

                    // Обновляем оставшуюся сумму по счёту
                    //remainingAmount -= payment.PaymentCoust;

                    // Помечаем платёж как использованный
                    usedPayments.Add(payment);
                    resultList.Add(lst);

                    // Если счёт полностью оплачен, прерываем цикл
                    if (remainingAmount <= 0) break;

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
        public async Task<IActionResult> UploadExcelFile(IFormFile file, [FromQuery]bool clear)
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
                    Put(new VariantAddDto {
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
                List<VariantPayment> b = new();
                double sumPayment = 0;
                for (int j = 0; j < c.Count; j++)
                {
                    b.Add(c[j]);
                    sumPayment += c[j].PaymentToInvoiceAmount;
                }

                for (int j = 0; j < b.Count; j++)
                {
                    b[j].ShareValue = $"{Math.Round(b[j].PaymentToInvoiceAmount / sumPayment * 100)}%";
                }

                a.AddRange(b);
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
                if(c == null) continue;
                List<VariantPayment> b = new();
                double sumPayment = 0;
                for (int j = 0; j < c.Count; j++)
                {
                    b.Add(c[j]);
                    sumPayment += c[j].PaymentToInvoiceAmount;
                }

                for (int j = 0; j < b.Count; j++)
                {
                    b[j].ShareValue = $"{Math.Round(b[j].PaymentToInvoiceAmount / sumPayment * 100)}%";
                }

                a.AddRange(b);
            }

            //for (int i = 0; i < a.Count; i++)
            //{
            //    a[i].ShareValue
            //}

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
    }
}
