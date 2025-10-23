using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace dotnetWebApp.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : Controller
    {
        // Basic Get function 
        [HttpGet] // GET /api/test
        public ActionResult<IEnumerable<string>> GetDataTest()
        {
            return new string[] { "Dom", "Deana" };
        }


        private readonly ILogger<TestController> _logger;

        public TestController(ILogger<TestController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}