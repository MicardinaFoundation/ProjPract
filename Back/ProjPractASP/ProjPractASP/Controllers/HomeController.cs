using Microsoft.AspNetCore.Mvc;
using ProjPractASP.Data;
using ProjPractASP.Model;

namespace ProjPractASP.Controllers
{
    [ApiController]
    [Route("[controller]")]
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
