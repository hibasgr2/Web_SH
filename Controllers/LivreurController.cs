using Web_SH.Models;
using Web_SH.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Web_SH.Entity;
using System.Linq;

namespace Web_SH.Controllers
{
    
    public class LivreurController : Controller
    {
        public readonly LivreurService _LivreurService;
        public readonly CommandeService _CommandeService;
        public LivreurController(LivreurService service, CommandeService CommandeService)
        {
            _LivreurService = service;
            _CommandeService = CommandeService;
        }

        public IActionResult SignUpLivreur()
        {
            return View();
        }

        
        public IActionResult SaveSignUp(LivreurSignupViewModel m)
        {
            
            var livreur = _LivreurService.CreateLivreur(m);

            TempData["SuccessMessage"] = $"Livreur créé avec succès. Votre matricule est : {livreur.Matricule}";

            return RedirectToAction("SignInLivreur", "Livreur");
        }

        public IActionResult SignInLivreur()
        {
            return View();
        }
        [Authorize(AuthenticationSchemes = "LivreurCookie")]
        [HttpPost]
        public IActionResult Livrer(int id)
        {
            var commande = _CommandeService.GetCommandeById(id);
            var livreurId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var livreur = _LivreurService.GetlivreurById(livreurId);

            if (commande == null)
                return NotFound();
            if (commande.Etat == EtatCommande.Livree)
                return RedirectToAction("Index");

            commande.Etat = EtatCommande.Livree;

            _CommandeService.UpdateComande(commande);
            livreur.NombreCommandeLivree--;

            if (livreur.NombreCommandeLivree < 3)
                livreur.Disponiblite = true ;
            _LivreurService.Updatelivreur(livreur);
            

            return RedirectToAction("Index");
        }

        

        [Authorize(AuthenticationSchemes = "LivreurCookie")]
        public IActionResult Index()
        {
            var livreurId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var livreur = _LivreurService.GetlivreurById(livreurId);
            var commandes = _LivreurService.GetAllCommandesByLivreur(livreurId);

            var viewModel = new LivreurViewModel
            {
                Livreur = livreur,
                Commandes = commandes
            };

            return View(viewModel);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> SignIn(LivreurSignINViewModel model)
        {
            if (!ModelState.IsValid)
                View("SignInLivreur", model);

            var Livreur = _LivreurService.SignIn(model);

            if (Livreur == null)
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect");
                View("SignInLivreur", model);
            }

            // HttpContext.Session.SetInt32("LivreurId", Livreur.Id);

            //User.Identity est de type IIdentity
            //Il contient seulement:

            //Name

            //IsAuthenticated

            //AuthenticationType



            //  Création des claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, Livreur.Id.ToString()),
                new Claim(ClaimTypes.Name, Livreur.Nom_complet),
                new Claim(ClaimTypes.Email, Livreur.Email),
                new Claim(ClaimTypes.Role, "Livreur"),
                new Claim("Livreur", "true")
            };


            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            //Création du cookie
            await HttpContext.SignInAsync(
                "LivreurCookie",
                principal
            );

          

            TempData["SuccessMessage"] = "Connexion réussie ! Veuillez consulter vos Commande a livree.";

            return RedirectToAction("Index", "Livreur");
        }

        public async Task<IActionResult> Logout()
        {
            // Supprime le cookie d'authentification
            await HttpContext.SignOutAsync("LivreurCookie");

            TempData["SuccessMessage"] = "Vous êtes déconnecté !";

            // Redirection vers la page de connexion
            return RedirectToAction("Index", "Home");
        }


    }
}
