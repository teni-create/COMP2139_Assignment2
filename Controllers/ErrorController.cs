using Microsoft.AspNetCore.Mvc;

namespace Assignment1.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error/404")]
        public IActionResult NotFound404()
        {
            return View("NotFound");
        }

        [Route("Error/500")]
        public IActionResult ServerError500()
        {
            return View("ServerError");
        }
        
        [Route("Error/{statusCode}")]
        public IActionResult HandleError(int statusCode)
        {
            if (statusCode == 404)
            {
                return View("NotFound");
            }
            return View("ServerError");
        }
    }
}