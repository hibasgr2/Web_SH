using Web_SH.Models;
using Web_SH.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Web_SH.Controllers
{
    [Authorize(AuthenticationSchemes = "ClientCookie")]
    public class CommandesController : Controller
    {
        private readonly CommandeService _service;

        public CommandesController(CommandeService service)
        {
            _service = service;
        }

        public IActionResult MesCommandesEnattente()
        {
            int clientId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
            );

            var commandes = _service.GetCommandesByClient(clientId).Where(c => c.Etat == Entity.EtatCommande.En_attente).ToList();

            return View(commandes);
        }
        public IActionResult MesCommandesLivree()
        {
            int clientId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
            );

            var commandes = _service.GetCommandesByClient(clientId).Where(c => c.Etat == Entity.EtatCommande.Livree).ToList();

            return View(commandes);
        }
    }
}
