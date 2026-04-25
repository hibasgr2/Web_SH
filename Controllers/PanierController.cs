using Web_SH.services;
using Web_SH.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Web_SH.Controllers
{

    [Authorize(AuthenticationSchemes = "ClientCookie")]
    public class PanierController : Controller
    {
        private readonly PanierService _service;

        public PanierController(PanierService service)
        {
            _service = service;
        }

       
        public IActionResult Index()
        {
            int clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            return View(_service.GetPanier(clientId));
        }



       
        [HttpPost]
        public IActionResult Ajouter(int produitId)
        {
            int clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            
            if (clientId == null)
                return RedirectToAction("SignInClient", "Client");

            _service.AjouterProduit(clientId, produitId);
            return RedirectToAction("Index");
        }

       

        [HttpPost]
        
        public IActionResult ModifierQuantite(int ligneId, int quantite)
        {
            _service.ModifierQuantite(ligneId, quantite);
            return RedirectToAction("Index");
        }

        [HttpPost]
        
        public IActionResult Valider()

        {
            int clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _service.ValiderCommande(clientId);
            return RedirectToAction("MesCommandesEnattente","Commandes");
        }

        public IActionResult Vider()
        {
            int clientId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _service.ViderPanier(clientId);
            return RedirectToAction("ListProduit", "Produit");
        }
    }


}

