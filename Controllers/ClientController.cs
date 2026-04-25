using Web_SH.Models;
using Web_SH.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Web_SH.Controllers
{
    public class ClientController : Controller
    {
        public readonly ClientService _clientService;

        public ClientController(ClientService clientService)
        {
            _clientService = clientService;
        }
        public IActionResult SignUpClient()
        {
            return View();
        }
        
        public IActionResult SaveSignUp(ClientSignupViewModel m)
        {
            _clientService.CreateClient(m);

			return RedirectToAction("SignInClient", "Client");
		}

        public IActionResult SignInClient()
        {
            return View();
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> SignIn(ClientSignINViewModel model)
        {
            if (!ModelState.IsValid)
				View("SignInClient", model);

			var client = _clientService.SignIn(model);

            if (client == null)
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect");
				View("SignInClient", model);
			}

            // HttpContext.Session.SetInt32("ClientId", client.Id);

            //User.Identity est de type IIdentity
            //Il contient seulement:

            //Name

            //IsAuthenticated

            //AuthenticationType



            //  Création des claims
             var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, client.Id.ToString()),
                new Claim(ClaimTypes.Name, client.Nom_complet),
                new Claim(ClaimTypes.Email, client.Email),
                new Claim("Client", "true")
            };


            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            //Création du cookie
            await HttpContext.SignInAsync(
                "ClientCookie",
                principal
            );

            TempData["SuccessMessage"] = "Connexion réussie ! Bienvenue sur SwiftDrop.";

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            // Supprime le cookie d'authentification
            await HttpContext.SignOutAsync("ClientCookie"); 

            TempData["SuccessMessage"] = "Vous êtes déconnecté !";

            // Redirection vers la page de connexion
            return RedirectToAction("Index", "Home");
        }

        [Authorize(AuthenticationSchemes = "ClientCookie")]
        public IActionResult Profil()
        {
            var clientId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (clientId == null)
                return RedirectToAction("SignIn");

            var client = _clientService.GetClientById(int.Parse(clientId));

            return View(client);
           
        }

    }
}
