using System.Diagnostics;
using ASPMVCTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPMVCTest.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult Index(IndexViewModel model)
        {
            switch (model.Op)
            {
                case Operation.ADD:
                    model.Result = model.Lhs + model.Rhs;
                    break;
                case Operation.SUB:
                    model.Result = model.Lhs - model.Rhs;
                    break;
                case Operation.MUL:
                    model.Result = model.Lhs * model.Rhs;
                    break;
                case Operation.DIV:
                    model.Result = model.Lhs / model.Rhs;
                    break;
            }
            return View(model);
        }
    }
}
