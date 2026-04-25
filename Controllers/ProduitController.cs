using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web_SH.Entity;
using Web_SH.Models;
using Web_SH.services;
using Web_SH.Services;

namespace Web_SH.Controllers
{
    public class ProduitController : Controller
    {
       
            public readonly ProduitService _produitService;
            public readonly CategoryService _categoryService;
            public readonly PanierService _panierService;
       
           
            public ProduitController(ProduitService produitService, CategoryService categoryService, PanierService panierService)
            {
                _produitService = produitService;
                _categoryService = categoryService;
                _panierService = panierService;
               
            }

        public IActionResult ListProduit(int? categorieId, int? minPrix, int? maxPrix)
        {
            Lists lists = new Lists();
            if (categorieId.HasValue && minPrix.HasValue && maxPrix.HasValue)
            {
                lists.Produits = _produitService.GetProdsByCats(
                    categorieId.Value,
                    minPrix.Value,
                    maxPrix.Value
                );
            }
            else
            {
                lists.Produits = _produitService.GetAllProduits();
            }

            lists.Categories = _categoryService.GetAllCategories();
            ChargerPanier();
           

            return View(lists);
        }

        protected void ChargerPanier()
        {
            if (User.Identity.IsAuthenticated)
            {
                int clientId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier));

                ViewBag.PanierCount = _panierService.GetNombreArticles(clientId);
            }
            else
            {
                ViewBag.PanierCount = 0;
            }
        }

        [HttpGet]
            public IActionResult AjouterProduit()
            {
                ProduitViewModel model = new ProduitViewModel
                {
                    Categories = _categoryService.GetAllCategories()
                };
                return View(model);
            }

            [HttpPost]
            public IActionResult SauvegarderProduit(ProduitViewModel p)
            {
                string images = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagesProduct");
                if (!Directory.Exists(images))
                    Directory.CreateDirectory(images);

                string fileName = DateTime.Now.ToString("yyyy_Mdd_HHmmss") + Path.GetExtension(p.ImageFile.FileName);
                string fullPath = Path.Combine(images, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    p.ImageFile.CopyTo(stream);
                }
                p.Image_Produit = "/imagesProduct/" + fileName;

                _produitService.CreateProduit(p);
                return RedirectToAction("AjouterProduit");
            }


            public IActionResult Detail(int Id)
            {
                Produit prod = _produitService.GetProduitById(Id);
                Categorie cat = _categoryService.GetCategoryById(prod.CategorieId);
                
                
                ProduitViewModel prodV = new ProduitViewModel
                {
                    Image_Produit = prod.Image_Produit,
                    Nom_Produit = prod.Nom_Produit,
                    Prix_unitaire = (double)prod.Prix_unitaire,
                    CategorieId = prod.CategorieId,
                    Categorie = cat,
                    Description = prod.Description,
                    StockProduit = prod.StockProduit,
                    Id = prod.Id,
              
                };
                return View(prodV);
            }

            

            [HttpPost]
            public IActionResult ProdFilter()
            {
                int MinPrix = int.Parse(Request.Form["minPrix"]);
                int MaxPrix = int.Parse(Request.Form["maxPrix"]);
                int Categorie_id = int.Parse(Request.Form["categorie_id"]);

                return RedirectToAction("ListProduit", new
                {
                    categorieId = Categorie_id,
                    minPrix = MinPrix,
                    maxPrix = MaxPrix
                });
            }
       
    }
   
}

