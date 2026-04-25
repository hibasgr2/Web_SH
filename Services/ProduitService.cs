using Microsoft.AspNetCore.Identity;
using Web_SH.Entity;
using Web_SH.Models;
using Web_SH.Repos;
using Microsoft.EntityFrameworkCore;


namespace Web_SH.Services
{
    public class ProduitService
    {
        private readonly ProduitRepos _produitRepos;

        public ProduitService(ProduitRepos produitRepos)
        {
            _produitRepos = produitRepos;
        }

        public List<Produit> GetAllProduits()
        {
            return _produitRepos.GetProduitsAll();
        }

        public Produit? GetProduitById(int id)
        {
            return _produitRepos.GetProduit(id);
        }

       


        public void CreateProduit(ProduitViewModel p)
        {
            Produit produit = new Produit
            {
                Nom_Produit = p.Nom_Produit,
                Image_Produit = p.Image_Produit,
                Prix_unitaire = p.Prix_unitaire,
                CategorieId = p.CategorieId,
                StockProduit = p.StockProduit,
                Description = p.Description
            };
            _produitRepos.Add(produit);
        }

        public List<Produit> GetProdsByCats(int id, int prixmin, int prixmax)
        {
            return _produitRepos.GetProdsByCat(id, prixmin, prixmax);
        }

        //public int CountProduit()
        //{
        //    return _produitRepos.GetProduitsAll().Count;
        //}


    }
}
