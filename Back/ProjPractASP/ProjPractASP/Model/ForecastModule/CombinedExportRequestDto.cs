namespace ProjPractASP.Model.ForecastModule
{
    public class CombinedExportRequestDto
    {
        // Параметры прогноза
        public DateTime CalculationStartDate { get; set; }
        public long SuppilerCode { get; set; }
        public long ContractCode { get; set; }

        // Параметры баланса
        public string MonthFrom { get; set; } = string.Empty;
        public string MonthTo { get; set; } = string.Empty;
        public List<long>? SupplierCodes { get; set; }
    }
}
