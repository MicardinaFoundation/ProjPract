using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ProjPractASP.Data;
using ProjPractASP.Model.ForecastModule;
using ProjPractASP.Services.Forecast;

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
