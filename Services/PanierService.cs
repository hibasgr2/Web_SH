using Web_SH.Data;
using Web_SH.Entity;
using Web_SH.Repos;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Web_SH.services
{
    public class PanierService 
    {
        private readonly PanierRepos _repo;
        private readonly ProduitRepos produitRepo;
        private readonly CommandeRepos commandeRepos;
        private readonly MyDBContext _dBContext;


        public PanierService(PanierRepos repo,ProduitRepos produitrepo, CommandeRepos commanderepos,MyDBContext dbContext)
        {
            _repo = repo;
            produitRepo = produitrepo;
            commandeRepos = commanderepos;
            _dBContext = dbContext;
        }

        public Panier GetPanier(int clientId)
        {
            return _repo.GetPanier(clientId) ?? new Panier { ClientId = clientId };
        }

        public int GetNombreArticles(int clientId)
        {
            var panier = _repo.GetPanier(clientId);
            return panier?.Lignes.Sum(l => l.Quantite) ?? 0;
        }

        public void AjouterProduit(int clientId, int produitId)
        {
            var panier = GetPanier(clientId);
            var produit = produitRepo.GetProduit(produitId);

            var ligne = panier.Lignes.FirstOrDefault(l => l.ProduitId == produitId);

            if (ligne != null)
                ligne.Quantite++;
            else
                panier.Lignes.Add(new LigneCommande
                {
                    ProduitId = produit.Id,
                    PrixUnitaire = produit.Prix_unitaire,
                    Quantite = 1
                });

            _repo.Save(panier);
        }

        public void ModifierQuantite(int ligneId, int quantite)
        {
            var ligne = _dBContext.LigneCommandes.Find(ligneId);

            if (ligne != null)
            {
                ligne.Quantite = quantite;
                ligne.PrixUnitaire *= quantite;
                _dBContext.SaveChanges();
            }
        }

        public Commande ValiderCommande(int clientId)
        {
            var panier = GetPanier(clientId);
            var client = _dBContext.Clients.Find(clientId);

            var livreur = _dBContext.Livreurs
                .Where(l => l.Disponiblite)
                .Where(l => l.Commandes.Count(c => c.Etat == EtatCommande.En_attente) < 3)
                .OrderBy(l => l.Commandes.Count(c => c.Etat == EtatCommande.En_attente))
                .FirstOrDefault();

            if (livreur == null)
                throw new Exception("Aucun livreur disponible pour le moment");



            var commande = new Commande
            {
                ClientId = clientId,
                LivreurId = livreur.Id,
                Adresse = client.Adresse,
                TotalCommande = panier.Lignes.Sum(l => l.PrixUnitaire),
                LignesCommande = panier.Lignes
            };

            
            foreach (var ligne in commande.LignesCommande)
            {
                ligne.Produit.StockProduit -= ligne.Quantite;
            }

           
            commandeRepos.AddCommande(commande,livreur);
            _repo.Supprimer(panier);

            return commande;
        }

        internal void ViderPanier(int clientId)
        {
            var panier = GetPanier(clientId);
            _repo.Supprimer(panier);
        }
    }

}
