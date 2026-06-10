using InterceptorFilter.ActionFilter;
using InterceptorFilter.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace InterceptorFilter.Controllers
{
    [ServiceFilter(typeof(ResponseHeaderActionFilter))]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // From Query 
        [HttpGet]
        public IActionResult FromQuery([FromQuery] ProductViewModel model)
        {
            return Ok(model);
        }

        // From Form
        [HttpPost]
        public IActionResult FromForm([FromForm] ProductViewModel model)
        {
            return Ok(model);
        }

        // From Body
        [HttpPost]
        public IActionResult FromBody ([FromBody] ProductViewModel model)
        {  
            return Ok(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
