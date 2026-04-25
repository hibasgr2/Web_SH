using Microsoft.EntityFrameworkCore;
using Web_SH.Data;
using Web_SH.Entity;
namespace Web_SH.Repos
{
    public class CommandeRepos
    {
        public readonly MyDBContext _dbContext;
        public readonly LivreurRepos livreurRepos;
        public CommandeRepos(MyDBContext dbContext, LivreurRepos livreurRepos)
        {
            _dbContext = dbContext;
            this.livreurRepos = livreurRepos;
        }
        public List<Commande> GetCommandesAll()
        {
            return _dbContext.Commandes.ToList();
        }

        public Commande? GetCommande(int id)
        {
            return _dbContext.Commandes.Find(id);
        }

        public void UpdateCommande(Commande commande)
        {
            _dbContext.Commandes.Update(commande);
            _dbContext.SaveChanges();
        }

        public void DeleteCommande(int id)
        {
            var commande = _dbContext.Commandes.Find(id);
            if (commande != null)
            {
                _dbContext.Commandes.Remove(commande);
                _dbContext.SaveChanges();
            }
        }

        public void AddCommande(Commande Commande,Livreur livreur)
        {
            Commande.Numero_Commande = $"CMD-{DateTime.Now:yyyyMMddHHmmss}-{Commande.Id:000}";
            _dbContext.Commandes.Add(Commande);
            _dbContext.SaveChanges();

            livreur.NombreCommandeLivree++;

            if(livreur.NombreCommandeLivree >= 3)
            {
                livreur.Disponiblite = false;
            }

            
            _dbContext.SaveChanges();

        }

        internal List<Commande> GetCommandesByClient(int clientId)
        {
            return _dbContext.Commandes
                      .Where(c => c.ClientId == clientId)
                      .OrderByDescending(c => c.DateCommande)
                      .ToList();
        }
    }
}
