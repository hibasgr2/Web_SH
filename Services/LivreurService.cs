using Microsoft.AspNetCore.Identity;
using Web_SH.Entity;
using Web_SH.Models;
using Web_SH.Repos;

namespace Web_SH.Services
{
    public class LivreurService
    {
        private readonly LivreurRepos _LivreurRepos;

        public LivreurService(LivreurRepos LivreurRepos)
        {
            _LivreurRepos = LivreurRepos;
        }

        public List<Livreur> GetAlllivreurs()
        {
            return _LivreurRepos.GetLivreursAll();
        }
        public List<Commande> GetAllCommandesByLivreur(int livreurId)
        {
           return _LivreurRepos.GetCommandes(livreurId);

        }

        public Livreur? GetlivreurById(int id)
        {
            return _LivreurRepos.GetLivreur(id);
        }
        public Livreur CreateLivreur(LivreurSignupViewModel m)
        {
            var livreur = new Livreur();
            livreur.Nom_complet = m.Nom_complet;
            livreur.Email = m.Email;
            livreur.Adresse = m.Adresse;
            livreur.NumeroTelephone = m.NumeroTelephone;
            var passwordHasher = new PasswordHasher<object>();
            string hashedPassword = passwordHasher.HashPassword(null, m.Password);
            livreur.Password = hashedPassword;
            _LivreurRepos.AddLivreur(livreur);
            return livreur;
        }

        public void Updatelivreur(Livreur livreur)
        {
            //var livreur = _LivreurRepos.GetLivreur(id);
            //if (livreur == null)
            //    throw new KeyNotFoundException("livreur non trouvée");
            //livreur.Nom_complet = m.Nom_complet;
            //livreur.Email = m.Email;
            //livreur.NumeroTelephone = m.NumeroTelephone;
            _LivreurRepos.UpdateLivreur(livreur);
        }
        public void Deletelivreur(int id)
        {
            var livreur = _LivreurRepos.GetLivreur(id);
            if (livreur == null)
                throw new KeyNotFoundException("livreur non trouvée");
            _LivreurRepos.DeleteLivreur(id);
        }

        public int Countlivreur()
        {
            return _LivreurRepos.GetLivreursAll().Count;
        }


        public Livreur? SignIn(LivreurSignINViewModel model)
        {
            return _LivreurRepos.GetByMatriculeAndPassword(
                model.Matricule,
                model.Password
            );
        }
    }
}
