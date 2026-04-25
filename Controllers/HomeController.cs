
using Web_SH.Entity;
using Web_SH.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Web_SH.Data;
using Web_SH.Services;

namespace Web_SH.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ClientService _Servicecl; 


        public HomeController(ILogger<HomeController> logger, ClientService servicecl)
        {
            _logger = logger;
            _Servicecl = servicecl;
        }

        public IActionResult Index()
        {
			var clientId = HttpContext.Session.GetInt32("ClientId");

			Client? client = null;

			if (clientId.HasValue)
			{
				// récupérer le client depuis la base
				//client = _dbContext.Clients.FirstOrDefault(c => c.Id == clientId.Value);
                client = _Servicecl.GetClientById(clientId.Value);
			}
			return View(client);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
