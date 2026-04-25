using Microsoft.EntityFrameworkCore;
using Web_SH.Data;
using Web_SH.Entity;
using Microsoft.AspNetCore.Identity;
namespace Web_SH.Repos
{
    public class LivreurRepos
    {
        public readonly MyDBContext _dbContext;
        private readonly IPasswordHasher<Livreur> _passwordHasher = new PasswordHasher<Livreur>();

        public LivreurRepos(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<Livreur> GetLivreursAll()
        {
            return _dbContext.Livreurs.ToList();
        }

        public List<Commande> GetCommandes(int livreurid)
        {
           return _dbContext.Commandes.Where(c => c.LivreurId == livreurid).Include(c => c.Client).ToList();
        }

        public Livreur? GetLivreur(int id)
        {
            return _dbContext.Livreurs.Find(id);
        }

        public void UpdateLivreur(Livreur livreur)
        {
            _dbContext.Livreurs.Update(livreur);
            _dbContext.SaveChanges();
        }

        public void DeleteLivreur(int id)
        {
            var livreur = _dbContext.Livreurs.Find(id);
            if (livreur != null)
            {
                _dbContext.Livreurs.Remove(livreur);
                _dbContext.SaveChanges();
            }
        }

        public void AddLivreur(Livreur livreur)
        {
            livreur.Matricule = $"MAT-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            //livreur.Matricule = $"MAT-{livreur.Nom_complet}-{livreur.Id}";

            _dbContext.Livreurs.Add(livreur);
            _dbContext.SaveChanges();
        }

        public Livreur? GetByMatriculeAndPassword(string matricule, string password)
        {
            var livreur = _dbContext.Livreurs.FirstOrDefault(c => c.Matricule == matricule);

            if (livreur != null && _passwordHasher.VerifyHashedPassword(livreur, livreur.Password, password)
                == PasswordVerificationResult.Success)
            {
                return livreur;
            }


            return null;
        }
    }
}