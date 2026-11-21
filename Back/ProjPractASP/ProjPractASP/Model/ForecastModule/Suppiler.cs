using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Model.ForecastModule
{
    /// <summary>
    /// Для компаний
    /// <para>Примечание: Лучше использовать класс CompanyVariant</para>
    /// </summary>
    public class Suppiler
    {
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Код компании (клиента)
        /// </summary>
        public long SuppilerCode { get; set; }
        /// <summary>
        /// Название клиента(компании)
        /// </summary>
        public string SuppilerName { get; set; } = string.Empty;

    }
}
