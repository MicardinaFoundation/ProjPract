namespace ProjPractASP.Model
{
    public class CompanyAddDto
    {
        /// <summary>
        /// Код компании
        /// </summary>
        public long CompanyCode { get; set; }
        /// <summary>
        /// Название компании
        /// </summary>
        public string CompanyName { get; set; }


    }

    public class CompanyEditDto
    {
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
