using Microsoft.EntityFrameworkCore;
using Web_SH.Data;
using Web_SH.Entity;

namespace Web_SH.Repos
{
    public class ProduitRepos
    {
        public readonly MyDBContext _dbContext;
        public ProduitRepos(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<Produit> GetProduitsAll()
        {
            return _dbContext.Produits.Include(p => p.Categorie).ToList();


            //return _dbContext.Produits.ToList();
        }

        public Produit? GetProduit(int id)
        {
            return _dbContext.Produits.Find(id);
        }

        public void UpdateProduit(Produit produit)
        {
            _dbContext.Produits.Update(produit);
            _dbContext.SaveChanges();
        }

        public void DeleteProduit(int id)
        {
            var produit = _dbContext.Produits.Find(id);
            if (produit != null)
            {
                _dbContext.Produits.Remove(produit);
                _dbContext.SaveChanges();
            }
        }

        public void Add(Produit produit)
        {
            _dbContext.Produits.Add(produit);
            _dbContext.SaveChanges();
        }

        internal List<Produit> GetProdsByCat(int id, int prixmin, int prixmax)
        {
            return _dbContext.Produits.Where(p => p.CategorieId == id && (p.Prix_unitaire >= prixmin && p.Prix_unitaire <= prixmax)).ToList();
        }

        internal Produit? GetProduitByCatId(int catid)
        {
            throw new NotImplementedException();
        }
    }
}
