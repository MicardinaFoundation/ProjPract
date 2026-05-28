using System.ComponentModel.DataAnnotations;

namespace ProjPractASP.Data
{
    public class CompanyVariant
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


    }
}
