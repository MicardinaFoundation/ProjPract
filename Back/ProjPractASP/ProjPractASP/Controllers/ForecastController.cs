using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ProjPractASP.Data;
using ProjPractASP.Model.ForecastModule;
using ProjPractASP.Services.Forecast;
using static ProjPractASP.Model.ForecastModule.SupplierBalanceDtos;

namespace ProjPractASP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForecastController : Controller
    {
        private readonly ILogger<ForecastController> _logger;
        private readonly CalculationDbContext _context;
        private readonly IPaymentForecastService _forecastService;
        private readonly IExportService _exportService;

        public ForecastController(ILogger<ForecastController> logger, CalculationDbContext context, IPaymentForecastService forecastService, IExportService exportService)
        {
            _logger = logger;
            _context = context;
            _forecastService = forecastService;
            _exportService = exportService;
        }

        #region ВЫЗОВЫ

        #region Расчёты (Основные)
        /// <summary>
        /// Расчитать график платежей (фактические + прогнозные)
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPost("CalculateAll")]
        public ForecastResult Calculate([FromBody] ForecastRequestDto requestDto)
        {
            return _forecastService.Calculate(requestDto);
        }

        [HttpPost("CalculateActual")]
        public List<ActualPaymentItem> CalculateActual([FromBody] ForecastRequestDto requestDto)
        {
            var res = _forecastService.Calculate(requestDto);
            return res.ActualPayments;
        }
        [HttpPost("CalculateForecast")]
        public List<ForecastPaymentItem> CalculateForecast([FromBody] ForecastRequestDto requestDto)
        {
            var res = _forecastService.Calculate(requestDto);
            return res.ForecastPayments;
        }

        [HttpPost("PaymentSummaryByDate")]
        public List<PaymentSummaryByDateDto> GetSummary([FromBody] ForecastRequestDto requestDto)
        {
            var result = _forecastService.Calculate(requestDto);

            var summary = result.ActualPayments
                .Select(x => new {Date = x.ForecastPaymentDate, Amount = x.PaymentAmount})
                .Concat(result.ForecastPayments
                    .Select(x => new { Date = x.ForecastPaymentDate, Amount = x.PaymentAmount }))
                .GroupBy(x => x.Date)
                .OrderBy(g => g.Key)
                .Select(g => new PaymentSummaryByDateDto
                {
                    PaymentDate = g.Key,
                    TotalAmount = g.Sum(x => x.Amount),
                })
                .ToList();

            return summary;
        }
        #endregion Расчёты (Основные)

        #region ВЗАИМОДЕЙСТВИЕ С БАЗАМИ

        #region Поставщики

        [HttpGet("Suppliers")] public List<Suppiler> GetSuppliers()
        {
            var a = _context.Suppilers.ToList();
            return a;
        }
        [HttpPut("Supplier")] public IActionResult AddSupplier([FromBody] Suppiler requestDto)
        {

            _context.Suppilers.Add(new()
            {
                SuppilerCode = requestDto.SuppilerCode,
                SuppilerName = requestDto.SuppilerName
            });
            _context.SaveChanges();

            return Ok();
        }
        [HttpPatch("Supplier")] public IActionResult EditSupplier([FromBody] Suppiler requestDto)
        {

            var variant = _context.Suppilers.FirstOrDefault(x => x.Id == requestDto.Id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            variant.SuppilerCode = requestDto.SuppilerCode;
            variant.SuppilerName = requestDto.SuppilerName;

            _context.Suppilers.Update(variant);
            _context.SaveChanges();

            return Ok();
        }
        [HttpDelete("Supplier/{id}")] public IActionResult DeleteSupplier(int id)
        {

            var variant = _context.Suppilers.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            if (id <= 0 || _context.Suppilers.ToList().Count <= 1) return NotFound();


            _context.Suppilers.Remove(variant);
            _context.SaveChanges();


            return Ok();
        }
        [HttpPut("Supplier/{id}")] public IActionResult DuplicateSupplier(int id)
        {

            var oldVariant = _context.Suppilers.FirstOrDefault(x => x.Id == id);
            if (oldVariant == null) return null;
            _context.Suppilers.Add(new()
            {
                SuppilerCode = oldVariant.SuppilerCode,
                SuppilerName = oldVariant.SuppilerName
            });
            _context.SaveChanges();


            return Ok();
        }
        [HttpPost("ImportSuppliers")] public async Task<IActionResult> ImportSuppilers(IFormFile file, [FromQuery] bool clear)
        {
            var error = ValidateFile(file);
            if (error != null) return error;

            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("Forec");

                var records = new List<Suppiler>();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets["Поставщики"];
                        if (worksheet?.Dimension == null)
                            return BadRequest("В файле отсутствует лист 'Поставщики'.");
                        //ImportSuppilerDebtsSection(package);
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var suppilerCode = worksheet.Cells[row, 1].Value?.ToString();
                            var suppilerName = worksheet.Cells[row, 2].Value?.ToString();

                            if (string.IsNullOrEmpty(suppilerCode) || string.IsNullOrEmpty(suppilerName)) continue;


                            records.Add(new()
                            {
                                SuppilerCode = long.Parse(suppilerCode),
                                SuppilerName = suppilerName,
                            });
                        }
                    }


                }

                if (clear)
                {
                    _context.Suppilers.RemoveRange(_context.Suppilers);
                }

                _context.Suppilers.AddRange(records);
                _context.SaveChanges();
                return Ok(new
                {
                    message = $"Импортировано записей: {records.Count}",
                    records
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка импорта {ex.Message}");
            }
        }


        #endregion

        #region Договоры
        [HttpGet("Contracts")] public List<Contract> GetContracts()
        {
            var a = _context.Contracts.ToList();
            return a;
        }
        [HttpPut("Contract")] public IActionResult AddContract([FromBody] Contract requestDto)
        {

            _context.Contracts.Add(new()
            {
                SuppilerCode = requestDto.SuppilerCode,
                ContractCode = requestDto.ContractCode,
                ExternalNumber = requestDto.ExternalNumber,
                ContractDate = requestDto.ContractDate,
            });
            _context.SaveChanges();

            return Ok();
        }
        [HttpPatch("Contract")] public IActionResult EditContract([FromBody] Contract requestDto)
        {

            var variant = _context.Contracts.FirstOrDefault(x => x.Id == requestDto.Id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            variant.SuppilerCode = requestDto.SuppilerCode;
            variant.ContractCode = requestDto.ContractCode;
            variant.ExternalNumber = requestDto.ExternalNumber;
            variant.ContractDate = requestDto.ContractDate;

            _context.Contracts.Update(variant);
            _context.SaveChanges();

            return Ok();
        }
        [HttpDelete("Contract/{id}")] public IActionResult DeleteContract(int id)
        {

            var variant = _context.Contracts.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            if (id <= 0 || _context.Suppilers.ToList().Count <= 1) return NotFound();


            _context.Contracts.Remove(variant);
            _context.SaveChanges();


            return Ok();
        }
        [HttpPut("Contract/{id}")] public IActionResult DuplicateContract(int id)
        {

            var oldVariant = _context.Contracts.FirstOrDefault(x => x.Id == id);
            if (oldVariant == null) return null;
            _context.Contracts.Add(new()
            {
                SuppilerCode = oldVariant.SuppilerCode,
                ContractCode = oldVariant.ContractCode,
                ExternalNumber = oldVariant.ExternalNumber,
                ContractDate = oldVariant.ContractDate
            });
            _context.SaveChanges();


            return Ok();
        }
        #endregion

        #region Условия договоров

        [HttpGet("ContractTerms")]public List<ContractTerms> GetContractTerms()
        {
            var a = _context.ContractTerms.ToList();
            return a;
        }
        [HttpPut("ContractTerm")]public IActionResult AddContractTerm([FromBody] ContractTerms requestDto)
        {

            _context.ContractTerms.Add(new()
            {
                ContractCode = requestDto.ContractCode,
                OrderYearMonth = requestDto.OrderYearMonth,
                PaymentDelayDays = requestDto.PaymentDelayDays,
            });
            _context.SaveChanges();

            return Ok();
        }
        [HttpPatch("ContractTerm")]public IActionResult EditContractTerm([FromBody] ContractTerms requestDto)
        {

            var variant = _context.ContractTerms.FirstOrDefault(x => x.Id == requestDto.Id);


            if (variant == null || variant.ContractCode == -1)
                return NotFound();

            variant.ContractCode = requestDto.ContractCode;
            variant.OrderYearMonth = requestDto.OrderYearMonth;
            variant.PaymentDelayDays = requestDto.PaymentDelayDays;

            _context.ContractTerms.Update(variant);
            _context.SaveChanges();

            return Ok();
        }
        [HttpDelete("ContractTerm/{id}")]public IActionResult DeleteContractTerm(int id)
        {

            var variant = _context.ContractTerms.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.ContractCode == -1)
                return NotFound();

            if (id <= 0 || _context.ContractTerms.ToList().Count <= 1) return NotFound();


            _context.ContractTerms.Remove(variant);
            _context.SaveChanges();


            return Ok();
        }
        [HttpPut("ContractTerm/{id}")]public IActionResult DuplicateContractTerm(int id)
        {

            var oldVariant = _context.ContractTerms.FirstOrDefault(x => x.Id == id);
            if (oldVariant == null) return null;
            _context.ContractTerms.Add(new()
            {
                ContractCode = oldVariant.ContractCode,
                OrderYearMonth = oldVariant.OrderYearMonth,
                PaymentDelayDays = oldVariant.PaymentDelayDays,
            });
            _context.SaveChanges();


            return Ok();
        }


        #endregion

        #region Доли отгрузки
        [HttpGet("ShipmentShares")]
        public List<ShipmentShare> GetShipmentShares()
        {
            var a = _context.ShipmentShares.ToList();
            return a;
        }
        [HttpPut("ShipmentShare")]
        public IActionResult AddShipmentShare([FromBody] ShipmentShareDto requestDto)
        {

            _context.ShipmentShares.Add(new()
            {
                SuppilerCode = requestDto.SuppilerCode,
                ShareMouth0 = (long)requestDto.ShareMouth0,
                ShareMouth1 = (long)requestDto.ShareMouth1,
                ShareMouth2 = (long)requestDto.ShareMouth2,
            });
            _context.SaveChanges();

            return Ok();
        }
        [HttpPatch("ShipmentShare")]
        public IActionResult EditShipmentShare([FromBody] ShipmentShareDto requestDto)
        {

            var variant = _context.ShipmentShares.FirstOrDefault(x => x.Id == requestDto.Id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            variant.SuppilerCode = requestDto.SuppilerCode;
            variant.ShareMouth0 = (long)requestDto.ShareMouth0;
            variant.ShareMouth1 = (long)requestDto.ShareMouth1;
            variant.ShareMouth2 = (long)requestDto.ShareMouth2;

            _context.ShipmentShares.Update(variant);
            _context.SaveChanges();

            return Ok();
        }
        [HttpDelete("ShipmentShare/{id}")]
        public IActionResult DeleteShipmentShare(int id)
        {

            var variant = _context.ShipmentShares.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            if (id <= 0 || _context.Suppilers.ToList().Count <= 1) return NotFound();


            _context.ShipmentShares.Remove(variant);
            _context.SaveChanges();


            return Ok();
        }
        [HttpPut("ShipmentShare/{id}")]
        public IActionResult DuplicateShipmentShare(int id)
        {

            var oldVariant = _context.ShipmentShares.FirstOrDefault(x => x.Id == id);
            if (oldVariant == null) return null;
            _context.ShipmentShares.Add(new()
            {
                SuppilerCode = oldVariant.SuppilerCode,
                ShareMouth0 = oldVariant.ShareMouth0,
                ShareMouth1 = oldVariant.ShareMouth1,
                ShareMouth2 = oldVariant.ShareMouth2
            });
            _context.SaveChanges();


            return Ok();
        }
        #endregion

        #region Долги
        [HttpGet("SupplierDebts")]
        public List<SuppilerDebt> GetSupplierDebts()
        {
            var a = _context.SuppilerDebts.ToList();
            return a;
        }
        [HttpPut("SupplierDebt")]
        public IActionResult AddSupplierDebt([FromBody] SuppilerDebt requestDto)
        {

            _context.SuppilerDebts.Add(new()
            {
                SuppilerCode = requestDto.SuppilerCode,
                ContractCode = requestDto.ContractCode,
                DebtDate = requestDto.DebtDate,
                DebtAmount = requestDto.DebtAmount,
            });
            _context.SaveChanges();

            return Ok();
        }
        [HttpPatch("SupplierDebt")]
        public IActionResult EditSupplierDebt([FromBody] SuppilerDebt requestDto)
        {

            var variant = _context.SuppilerDebts.FirstOrDefault(x => x.Id == requestDto.Id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            variant.SuppilerCode = requestDto.SuppilerCode;
            variant.ContractCode = requestDto.ContractCode;
            variant.DebtDate = requestDto.DebtDate;
            variant.DebtAmount = requestDto.DebtAmount;

            _context.SuppilerDebts.Update(variant);
            _context.SaveChanges();

            return Ok();
        }
        [HttpDelete("SupplierDebt/{id}")]
        public IActionResult DeleteSupplierDebt(int id)
        {

            var variant = _context.SuppilerDebts.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            if (id <= 0 || _context.SuppilerDebts.ToList().Count <= 1) return NotFound();


            _context.SuppilerDebts.Remove(variant);
            _context.SaveChanges();


            return Ok();
        }
        [HttpPut("SupplierDebt/{id}")]
        public IActionResult DuplicateSupplierDebt(int id)
        {

            var oldVariant = _context.SuppilerDebts.FirstOrDefault(x => x.Id == id);
            if (oldVariant == null) return null;
            _context.SuppilerDebts.Add(new()
            {
                SuppilerCode = oldVariant.SuppilerCode,
                ContractCode = oldVariant.ContractCode,
                DebtDate = oldVariant.DebtDate,
                DebtAmount = oldVariant.DebtAmount
            });
            _context.SaveChanges();


            return Ok();
        }
        [HttpPost("ImportSupplierDebts")]
        public async Task<IActionResult> ImportSuppilerDebts(IFormFile file, [FromQuery] bool clear)
        {
            var error = ValidateFile(file);
            if (error != null) return error;

            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("Forec");

                var records = new List<SuppilerDebt>();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets["Долги"];
                        if (worksheet?.Dimension == null)
                            return BadRequest("В файле отсутствует лист 'Долг' (Задолженость перед поставщиками)");
                        //ImportSuppilerDebtsSection(package);
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var suppilerCode = worksheet.Cells[row, 1].Value?.ToString();
                            var contractCode = worksheet.Cells[row, 2].Value?.ToString();
                            var debtDateStr = worksheet.Cells[row, 3].Value?.ToString();
                            var debtAmountStr = worksheet.Cells[row, 4].Value?.ToString();

                            if (string.IsNullOrEmpty(suppilerCode) || string.IsNullOrEmpty(contractCode)) continue;

                            DateTime debtDate;
                            if (!DateTime.TryParse(debtDateStr, out debtDate)) continue;

                            decimal debtAmount = 0;
                            if (!string.IsNullOrEmpty(debtAmountStr))
                                debtAmount = decimal.Parse(debtAmountStr);

                            records.Add(new()
                            {
                                SuppilerCode = long.Parse(suppilerCode),
                                ContractCode = long.Parse(contractCode),
                                DebtDate = debtDate,
                                DebtAmount = debtAmount,
                            });
                        }
                    }


                }

                if (clear)
                {
                    _context.SuppilerDebts.RemoveRange(_context.SuppilerDebts);
                }

                _context.SuppilerDebts.AddRange(records);
                _context.SaveChanges();
                return Ok(new
                {
                    message = $"Импортировано записей: {records.Count}",
                    records
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка импорта {ex.Message}");
            }
        }


        #endregion

        #region Фактические отгрузки
        [HttpGet("ActualShipments")]
        public List<Shipment> GetActualShipments()
        {
            var a = _context.Shipments.ToList();
            return a;
        }
        [HttpPut("ActualShipment")]
        public IActionResult AddActualShipment([FromBody] Shipment requestDto)
        {

            _context.Shipments.Add(new()
            {
                SuppilerCode = requestDto.SuppilerCode,
                ContractCode = requestDto.ContractCode,
                OrderNumber = requestDto.OrderNumber,
                ShipmentDocNumber = requestDto.ShipmentDocNumber,
                ShipmentDate = requestDto.ShipmentDate,
                ShipmentAmount = requestDto.ShipmentAmount,
            });
            _context.SaveChanges();

            return Ok();
        }
        [HttpPatch("ActualShipment")]
        public IActionResult EditActualShipment([FromBody] Shipment requestDto)
        {

            var variant = _context.Shipments.FirstOrDefault(x => x.Id == requestDto.Id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            variant.SuppilerCode = requestDto.SuppilerCode;
            variant.ContractCode = requestDto.ContractCode;
            variant.OrderNumber = requestDto.OrderNumber;
            variant.ShipmentDocNumber = requestDto.ShipmentDocNumber;
            variant.ShipmentDate = requestDto.ShipmentDate;
            variant.ShipmentAmount = requestDto.ShipmentAmount;

            _context.Shipments.Update(variant);
            _context.SaveChanges();

            return Ok();
        }
        [HttpDelete("ActualShipment/{id}")]
        public IActionResult DeleteActualShipment(int id)
        {

            var variant = _context.Shipments.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            if (id <= 0 || _context.Shipments.ToList().Count <= 1) return NotFound();


            _context.Shipments.Remove(variant);
            _context.SaveChanges();


            return Ok();
        }
        [HttpPut("ActualShipment/{id}")]
        public IActionResult DuplicateActualShipment(int id)
        {

            var oldVariant = _context.Shipments.FirstOrDefault(x => x.Id == id);
            if (oldVariant == null) return null;
            _context.Shipments.Add(new()
            {
                SuppilerCode = oldVariant.SuppilerCode,
                ContractCode = oldVariant.ContractCode,
                OrderNumber = oldVariant.OrderNumber,
                ShipmentDocNumber = oldVariant.ShipmentDocNumber,
                ShipmentDate = oldVariant.ShipmentDate,
                ShipmentAmount = oldVariant.ShipmentAmount
            });
            _context.SaveChanges();


            return Ok();
        }
        [HttpPost("ImportActualShipments")]
        public async Task<IActionResult> ImportActualShipments(IFormFile file, [FromQuery] bool clear)
        {
            var error = ValidateFile(file);
            if (error != null) return error;

            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("Forec");

                var records = new List<Shipment>();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets["Отгрузки"];
                        if (worksheet?.Dimension == null)
                            return BadRequest("В файле отсутствует лист 'Отгрузки' (Задолженость перед поставщиками). Подпишите нормально лист.");
                        //ImportSuppilerDebtsSection(package);
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var suppilerCode = worksheet.Cells[row, 1].Value?.ToString();
                            var contractCode = worksheet.Cells[row, 2].Value?.ToString();
                            var orderNumber = worksheet.Cells[row, 3].Value?.ToString();
                            var shipmentDocNumber = worksheet.Cells[row, 4].Value?.ToString();
                            var shipmentDateStr = worksheet.Cells[row, 5].Value?.ToString();
                            var shipmentAmountStr = worksheet.Cells[row, 6].Value?.ToString();

                            if (string.IsNullOrEmpty(suppilerCode) || string.IsNullOrEmpty(contractCode)) continue;

                            DateTime shipmentDate;
                            if (!DateTime.TryParse(shipmentDateStr, out shipmentDate)) continue;

                            decimal shipmentAmount = 0;
                            if (!string.IsNullOrEmpty(shipmentAmountStr))
                                shipmentAmount = decimal.Parse(shipmentAmountStr);

                            records.Add(new()
                            {
                                SuppilerCode = long.Parse(suppilerCode),
                                ContractCode = long.Parse(contractCode),
                                OrderNumber = long.Parse(orderNumber ?? "0"),
                                ShipmentDocNumber = long.Parse(shipmentDocNumber ?? "0"),
                                ShipmentDate = shipmentDate,
                                ShipmentAmount = shipmentAmount,
                            });
                        }
                    }


                }

                if (clear)
                {
                    _context.Shipments.RemoveRange(_context.Shipments);
                }

                _context.Shipments.AddRange(records);
                _context.SaveChanges();
                return Ok(new
                {
                    message = $"Импортировано записей: {records.Count}",
                    records
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка импорта {ex.Message}");
            }
        }
        #endregion

        #region Оплаты (пока заглушка)

        #endregion

        #region Заказы поставщикам
        [HttpGet("Orders")] public List<Order> GetOrders()
        {
            var a = _context.Orders.ToList();
            return a;
        }
        [HttpPut("OrderToSupplier")] public IActionResult AddOrderToSupplier([FromBody] Order requestDto)
        {

            _context.Orders.Add(new()
            {
                SuppilerCode = requestDto.SuppilerCode,
                ContractCode = requestDto.ContractCode,
                OrderNumber = requestDto.OrderNumber,
                OrderYearMonth = requestDto.OrderYearMonth,
                OrderAmount = requestDto.OrderAmount,
            });
            _context.SaveChanges();

            return Ok();
        }
        [HttpPatch("OrderToSupplier")] public IActionResult EditOrderToSupplier([FromBody] Order requestDto)
        {

            var variant = _context.Orders.FirstOrDefault(x => x.Id == requestDto.Id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            variant.SuppilerCode = requestDto.SuppilerCode;
            variant.ContractCode = requestDto.ContractCode;
            variant.OrderNumber = requestDto.OrderNumber;
            variant.OrderYearMonth = requestDto.OrderYearMonth;
            variant.OrderAmount = requestDto.OrderAmount;

            _context.Orders.Update(variant);
            _context.SaveChanges();

            return Ok();
        }
        [HttpDelete("OrderToSupplier/{id}")] public IActionResult DeleteOrderToSupplier(int id)
        {

            var variant = _context.Orders.FirstOrDefault(x => x.Id == id);


            if (variant == null || variant.SuppilerCode == -1)
                return NotFound();

            if (id <= 0 || _context.Orders.ToList().Count <= 1) return NotFound();


            _context.Orders.Remove(variant);
            _context.SaveChanges();


            return Ok();
        }
        [HttpPut("OrderToSupplier/{id}")] public IActionResult DuplicateOrderToSupplier(int id)
        {

            var oldVariant = _context.Orders.FirstOrDefault(x => x.Id == id);
            if (oldVariant == null) return null;
            _context.Orders.Add(new()
            {
                SuppilerCode = oldVariant.SuppilerCode,
                ContractCode = oldVariant.ContractCode,
                OrderNumber = oldVariant.OrderNumber,
                OrderYearMonth = oldVariant.OrderYearMonth,
                OrderAmount = oldVariant.OrderAmount
            });
            _context.SaveChanges();


            return Ok();
        }
        [HttpPost("ImportOrders")]
        public async Task<IActionResult> ImportOrderToSupplier(IFormFile file, [FromQuery] bool clear)
        {
            var error = ValidateFile(file);
            if (error != null) return error;

            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("Forec");

                var records = new List<Order>();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets["Заказы"];
                        if (worksheet?.Dimension == null)
                            return BadRequest("В файле отсутствует лист 'Заказы'. Подпишите нормально лист.");
                        //ImportSuppilerDebtsSection(package);
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var suppilerCode = worksheet.Cells[row, 1].Value?.ToString();
                            var contractCode = worksheet.Cells[row, 2].Value?.ToString();
                            var orderNumber = worksheet.Cells[row, 3].Value?.ToString();
                            var orderYearMonth = worksheet.Cells[row, 4].Value?.ToString();
                            var shipmentAmountStr = worksheet.Cells[row, 5].Value?.ToString();

                            if (string.IsNullOrEmpty(suppilerCode) || string.IsNullOrEmpty(contractCode)) continue;

                            DateTime shipmentDate;
                            if (!DateTime.TryParse(orderYearMonth, out shipmentDate)) continue;

                            decimal shipmentAmount = 0;
                            if (!string.IsNullOrEmpty(shipmentAmountStr))
                                shipmentAmount = decimal.Parse(shipmentAmountStr);
                            var parts = orderYearMonth.Split('.');
                            int year = int.Parse(parts[0]);
                            int month = int.Parse(parts[1]);
                            var dt = $"{year}.{month:00}";
                            records.Add(new()
                            {
                                SuppilerCode = long.Parse(suppilerCode),
                                ContractCode = long.Parse(contractCode),
                                OrderNumber = long.Parse(orderNumber ?? "0"),
                                OrderYearMonth = dt,
                                OrderAmount = shipmentAmount,
                            });
                        }
                    }


                }

                if (clear)
                {
                    _context.Orders.RemoveRange(_context.Orders);
                }

                _context.Orders.AddRange(records);
                _context.SaveChanges();
                return Ok(new
                {
                    message = $"Импортировано записей: {records.Count}",
                    records
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка импорта {ex.Message}");
            }
        }
        #endregion

        #endregion

        #region Экспорт
        [HttpPost("ExportToExcel")]
        public IActionResult ExportResultToExcel([FromBody] ForecastRequestDto requestDto)
        {
            try
            {
                var result = _forecastService.Calculate(requestDto);
                var fileBytes = _exportService.ExportForecastToExcel(result);

                string fileName = $"Прогноз_{requestDto.SuppilerCode}_{requestDto.ContractCode}_{requestDto.CalculationStartDate}_{DateTime.Now.ToBinary}.xlsx";

                return File(fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                    );
            }
            catch ( Exception ex )
            {
                return StatusCode(500, $"Ошибка экспорта: {ex.Message}");
            }
        }
        /// <summary>
        /// Экспорт только баланса поставщика в xlsx
        /// </summary>
        [HttpPost("ExportBalanceToExcel")]
        public IActionResult ExportBalanceToExcel([FromBody] SupplierBalanceRequestDto request)
        {
            try
            {
                var balance = Calculate(request);
                var fileBytes = _exportService.ExportSupplierBalanceToExcel(balance);

                string fileName = $"Баланс_поставщика_{request.MonthFrom}_{request.MonthTo}.xlsx";

                return File(
                    fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка экспорта баланса");
                return StatusCode(500, $"Ошибка экспорта: {ex.Message}");
            }
        }

        /// <summary>
        /// Комбинированный экспорт: прогноз + баланс в одном файле
        /// </summary>
        [HttpPost("ExportCombinedToExcel")]
        public IActionResult ExportCombinedToExcel([FromBody] CombinedExportRequestDto request)
        {
            try
            {
                // Расчёт прогноза
                var forecast = _forecastService.Calculate(new ForecastRequestDto
                {
                    CalculationStartDate = request.CalculationStartDate,
                    SuppilerCode = request.SuppilerCode,
                    ContractCode = request.ContractCode,
                });

                // Расчёт баланса
                var balance = Calculate(new SupplierBalanceRequestDto
                {
                    MonthFrom = request.MonthFrom,
                    MonthTo = request.MonthTo,
                    SupplierCodes = request.SupplierCodes,
                });

                var fileBytes = _exportService.ExportCombinedToExcel(forecast, balance);

                string fileName = $"Прогноз_и_Баланс_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(
                    fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка комбинированного экспорта");
                return StatusCode(500, $"Ошибка экспорта: {ex.Message}");
            }
        }
        #endregion


        #endregion

        #region РАСЧЁТ БАЛАНСА

        #region General
        [HttpPost("SupplierBalance")]
        public SupplierBalanceResult Calculate(SupplierBalanceRequestDto request)
        {
            var months = GetMonthsRange(request.MonthFrom, request.MonthTo);
            if (months.Count == 0)
                return new SupplierBalanceResult();

<<<<<<< HEAD
            // Начало периода. Долг берётся на эту дату и НЕ модифицируется.
            var periodStart = new DateTime(months[0].Year, months[0].Month, 1);

            var supplierCodes = ResolveSupplierCodes(request.SupplierCodes);
=======
            // Дата расчёта = 1-е число первого месяца (если не задана явно)
            DateTime calcDate = request.CalculationDate
                ?? new DateTime(months[0].Year, months[0].Month, 1);

            var supplierCodes = ResolveSupplierCodes(request.SupplierCodes);

>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
            var rows = new List<SupplierBalanceRow>();

            foreach (var supplierCode in supplierCodes)
            {
<<<<<<< HEAD
                foreach (var contractCode in GetContractCodes(supplierCode))
                {
                    var forecast = _forecastService.Calculate(new ForecastRequestDto
                    {
                        CalculationStartDate = periodStart,   
=======
                var contractCodes = GetContractCodes(supplierCode);

                foreach (var contractCode in contractCodes)
                {
                    var forecast = _forecastService.Calculate(new ForecastRequestDto
                    {
                        CalculationStartDate = calcDate,
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                        SuppilerCode = supplierCode,
                        ContractCode = contractCode,
                    });

<<<<<<< HEAD
                    var forecastItems = forecast.ForecastPayments
                        .Where(p => p.ForecastShipmentDate >= periodStart)
                        .ToList();

                    var coveredDocs = forecast.ActualPayments
                        .Select(a => a.ShipmentDocNumber)
                        .ToHashSet();

                    var actualInPeriod = _context.Shipments
                        .Where(s => s.SuppilerCode == supplierCode
                                 && s.ContractCode == contractCode
                                 && s.ShipmentDate >= periodStart)
                        .ToList()
                        .Where(s => !coveredDocs.Contains(s.ShipmentDocNumber))
                        .Select(s => new ForecastPaymentItem
                        {
                            SuppilerCode = supplierCode,
                            ContractCode = contractCode,
                            OrderNumber = s.OrderNumber,
                            ForecastShipmentDate = s.ShipmentDate,
                            ForecastShipmentAmount = s.ShipmentAmount,
                            ForecastPaymentDate = SchedulePaymentDate(s),
                            PaymentAmount = s.ShipmentAmount,
                        })
                        .ToList();

                    // Долг на начало периода 
=======
                    // Долг на начало периода = долг на дату расчёта
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                    decimal debtStart = forecast.DebtOnStartDate;

                    var supplier = _context.Suppilers
                        .FirstOrDefault(s => s.SuppilerCode == supplierCode);

                    foreach (var month in months)
                    {
<<<<<<< HEAD
                        var mStart = new DateTime(month.Year, month.Month, 1);
                        var mEnd = mStart.AddMonths(1).AddSeconds(-1);

                        // Оплаты по фактическим неоплаченным отгрузкам(эти отгрузки сидят во входящем долге)
                        decimal paymentActual = forecast.ActualPayments
                            .Where(p => p.ForecastPaymentDate >= mStart && p.ForecastPaymentDate <= mEnd)
                            .Sum(p => p.PaymentAmount);

                        // Отгрузки за месяц
                        decimal shipmentFact = actualInPeriod
                            .Where(p => p.ForecastShipmentDate >= mStart && p.ForecastShipmentDate <= mEnd)
                            .Sum(p => p.ForecastShipmentAmount);

                        decimal shipmentForecast = forecastItems
                            .Where(p => p.ForecastShipmentDate >= mStart && p.ForecastShipmentDate <= mEnd)
                            .Sum(p => p.ForecastShipmentAmount);

                        // Оплаты за месяц — ТОЛЬКО по отгрузкам, учтённым в балансе
                        decimal paymentNew = forecastItems.Concat(actualInPeriod)
                            .Where(p => p.ForecastPaymentDate >= mStart && p.ForecastPaymentDate <= mEnd)
                            .Sum(p => p.PaymentAmount);

                        decimal shipmentTotal = shipmentFact + shipmentForecast;
                        decimal paymentTotal = paymentActual + paymentNew;
=======
                        var monthStart = new DateTime(month.Year, month.Month, 1);
                        var monthEnd = monthStart.AddMonths(1).AddSeconds(-1);





                        //Отгрузка факт (неоплаченная, из графика) за месяц
                        decimal shipmentFact = forecast.ActualPayments
                            .Where(p => p.ShipmentDate >= monthStart && p.ShipmentDate <= monthEnd)
                            .Sum(p => p.PaymentAmount);
                        //Отгрузка прогноз за месяц
                        decimal shipmentForecast = forecast.ForecastPayments
                            .Where(p => p.ForecastShipmentDate >= monthStart && p.ForecastShipmentDate <= monthEnd)
                            .Sum(p => p.ForecastShipmentAmount);
                        //Прогноз оплат за месяц (по факт. неоплаченным + по прогнозным отгрузкам)
                        decimal paymentActual = forecast.ActualPayments
                            .Where(p => p.ForecastPaymentDate >= monthStart && p.ForecastPaymentDate <= monthEnd)
                            .Sum(p => p.PaymentAmount);

                        decimal paymentForecast = forecast.ForecastPayments
                            .Where(p => p.ForecastPaymentDate >= monthStart && p.ForecastPaymentDate <= monthEnd)
                            .Sum(p => p.PaymentAmount);

                        decimal paymentTotal = paymentActual + paymentForecast;
                        decimal shipmentTotal = shipmentFact + shipmentForecast;





                        //Долг на конец = Долг на начало + Отгрузки - Оплаты
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                        decimal debtEnd = debtStart + shipmentTotal - paymentTotal;

                        rows.Add(new SupplierBalanceRow
                        {
                            SupplierCode = supplierCode,
                            SupplierName = supplier?.SuppilerName ?? $"Поставщик {supplierCode}",
                            ContractCode = contractCode,
                            Month = $"{month.Year}.{month.Month:D2}",
                            DebtStart = debtStart,
                            ShipmentFact = shipmentFact,
                            ShipmentForecast = shipmentForecast,
                            ShipmentTotal = shipmentTotal,
                            PaymentForecast = paymentTotal,
                            DebtEnd = debtEnd,
                        });

<<<<<<< HEAD
=======
                        // Долг  переносится на следующий месяц
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
                        debtStart = debtEnd;
                    }
                }
            }

            return new SupplierBalanceResult
            {
                MonthFrom = request.MonthFrom,
                MonthTo = request.MonthTo,
<<<<<<< HEAD
                CalculationDate = periodStart,
                Rows = rows,
            };
        }

        /// <summary>Дата платежа для фактической отгрузки внутри периода: отгрузка + отсрочка</summary>
        private DateTime SchedulePaymentDate(Shipment s)
        {
            var order = _context.Orders
                .FirstOrDefault(o => o.OrderNumber == s.OrderNumber
                                  && o.SuppilerCode == s.SuppilerCode);

            int delay = 0;
            if (order != null)
            {
                delay = _context.ContractTerms
                    .FirstOrDefault(t => t.ContractCode == s.ContractCode
                                      && t.OrderYearMonth == order.OrderYearMonth)
                    ?.PaymentDelayDays ?? 0;
            }

            return ShiftToWorkingDay(s.ShipmentDate.AddDays(delay));
        }

        private static DateTime ShiftToWorkingDay(DateTime date)
        {
            var d = DateOnly.FromDateTime(date);
            while (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                d = d.AddDays(1);
            return d.ToDateTime(TimeOnly.MinValue);
        }

=======
                CalculationDate = calcDate,
                Rows = rows,
            };
        }
>>>>>>> f3deaa5c401720cecf8f3952dea010764c946426
        #endregion

        #region Вспомогательное
        /// <summary>
        /// Определить список поставщиков по фильтру (пусто = все)
        /// </summary>
        private List<long> ResolveSupplierCodes(List<long>? filter)
        {
            if (filter != null && filter.Count > 0)
                return filter.Distinct().ToList();
            //_context.SuppilerDebts
            // Все поставщики, по которым есть данные
            var fromShipments = _context.Shipments.Select(s => s.SuppilerCode);
            var fromOrders = _context.Orders.Select(o => o.SuppilerCode);
            var fromDebts = _context.SuppilerDebts.Select(d => d.SuppilerCode);

            return fromShipments
                .Union(fromOrders)
                .Union(fromDebts)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }

        /// <summary>
        /// Получить договоры поставщика (из отгрузок и заказов)
        /// </summary>
        private List<long> GetContractCodes(long supplierCode)
        {
            var fromShipments = _context.Shipments
                .Where(s => s.SuppilerCode == supplierCode)
                .Select(s => s.ContractCode);

            var fromOrders = _context.Orders
                .Where(o => o.SuppilerCode == supplierCode)
                .Select(o => o.ContractCode);

            var fromDebts = _context.SuppilerDebts
                .Where(d => d.SuppilerCode == supplierCode)
                .Select(d => d.ContractCode);

            return fromShipments
                .Union(fromOrders)
                .Union(fromDebts)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }

        /// <summary>
        /// Построить список месяцев между MonthFrom и MonthTo включительно
        /// </summary>
        private static List<DateOnly> GetMonthsRange(string monthFrom, string monthTo)
        {
            var result = new List<DateOnly>();
            if (string.IsNullOrEmpty(monthFrom) || string.IsNullOrEmpty(monthTo))
                return result;

            var from = ParseMonth(monthFrom);
            var to = ParseMonth(monthTo);
            if (from > to) (from, to) = (to, from);

            var current = from;
            while (current <= to)
            {
                result.Add(current);
                current = current.AddMonths(1);
            }
            return result;
        }

        /// <summary>
        /// Разобрать "2026.09" → DateOnly(2026-09-01)
        /// </summary>
        private static DateOnly ParseMonth(string yearMonth)
        {
            var parts = yearMonth.Split('.');
            return new DateOnly(int.Parse(parts[0]), int.Parse(parts[1]), 1);
        }
        #endregion

        #endregion


        private IActionResult? ValidateFile(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл пустой или его не было");

            var extention = Path.GetExtension(file.FileName).ToLower();
            if (extention != ".xlsx" && extention != ".xls")
                return BadRequest("Недоддерживаемый тип файла. Загрузите правильный тип файла (.xlsx или .xls)");

            return null;
        }
    }
    public class PaymentSummaryByDateDto
    {
        public DateTime PaymentDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
