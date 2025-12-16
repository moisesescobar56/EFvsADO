using Microsoft.AspNetCore.Mvc;
using Performance.BL;
using Performance.EN;

namespace Performance.UI.Web.Controllers
{
    public class StressController : Controller
    {
        private readonly StressService _service;

        public StressController(StressService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var resultados = new List<StressResult>
        {
            //_service.StressADO(5),
            //_service.StressEF(5),
            //_service.StressADO(15),
            //_service.StressEF(15),
            //_service.StressADO(25),
            //_service.StressEF(25),
            _service.StressADO(30),
            _service.StressEF(30),
        };

            return View(resultados);
        }
    }
}
