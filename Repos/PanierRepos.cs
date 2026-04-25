using Web_SH.Data;
using Web_SH.Entity;
using Microsoft.EntityFrameworkCore;

namespace Web_SH.Repos
{
    public class PanierRepos 
    {
        public readonly MyDBContext _dbContext;


        public PanierRepos(MyDBContext context)
        {
            _dbContext = context;
        }

        public Panier GetPanier(int clientId)
        {
            return _dbContext.Paniers
                .Include(p => p.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefault(p => p.ClientId == clientId);
        }

        public void Save(Panier panier)
        {
            _dbContext.Update(panier);
            _dbContext.SaveChanges();
        }

        public void Supprimer(Panier panier)
        {
            _dbContext.Paniers.Remove(panier);
            _dbContext.SaveChanges();
        }
    }

}
