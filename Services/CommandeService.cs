using Microsoft.AspNetCore.Identity;
using Web_SH.Entity;
using Web_SH.Models;
using Web_SH.Repos;

namespace Web_SH.Services
{
    public class CommandeService
    {
        private readonly CommandeRepos _commandeRepos;

        public CommandeService(CommandeRepos commandeRepos)
        {
            _commandeRepos = commandeRepos;
        }

        public List<Commande> GetAllCommande()
        {
            return _commandeRepos.GetCommandesAll();
        }

        public Commande? GetCommandeById(int id)
        {
            return _commandeRepos.GetCommande(id);
        }

        public List<Commande> GetCommandesByClient(int clientId)
        {
          return  _commandeRepos.GetCommandesByClient(clientId);
        }

     
        //public void DeleteCommande(int id)
        //{
        //    var client = _commandeRepos.GetCommande(id);
        //    if (client == null)
        //        throw new KeyNotFoundException("Commande non trouvée");
        //    _commandeRepos.DeleteCommande(id);
        //}

        public void UpdateComande(Commande commande)
        {
            if (commande == null)
                throw new KeyNotFoundException("Commande non trouvée");
            _commandeRepos.UpdateCommande(commande);

        }

        public int CountCommande()
        {
            return _commandeRepos.GetCommandesAll().Count;
        }
    }
}
