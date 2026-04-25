using Web_SH.Entity;
using Web_SH.Repos;
using Web_SH.Models;
using Microsoft.AspNetCore.Identity;

namespace Web_SH.Services
{
    public class ClientService
    {
        private readonly ClientsRepos _clientsRepos;

        public ClientService(ClientsRepos clientsRepos)
        {
            _clientsRepos = clientsRepos;
        }

        public List<Client> GetAllClients()
        {
            return _clientsRepos.GetClientsAll();
        }

        public Client? GetClientById(int id)
        {
            return _clientsRepos.GetClient(id);
        }
        public void CreateClient(ClientSignupViewModel m)
        {
            var client = new Client();
            client.Nom_complet = m.Nom_complet;
            client.Email = m.Email;
            client.Adresse = m.Adresse;
            client.NumeroTelephone = m.NumeroTelephone;
            var passwordHasher = new PasswordHasher<object>();
            string hashedPassword = passwordHasher.HashPassword(null,m.Password);
            client.Password = hashedPassword;
            _clientsRepos.AddClient(client);
        }

        public void UpdateClient(int id,ClientSignupViewModel m)
        {
            var client = _clientsRepos.GetClient(id);
            if (client == null)
                throw new KeyNotFoundException("Client non trouvée");
            client.Nom_complet = m.Nom_complet;
            client.Email = m.Email;
            client.NumeroTelephone = m.NumeroTelephone;
            _clientsRepos.UpdateClient(client);
        }
        public void DeleteClient(int id)
        {
            var client = _clientsRepos.GetClient(id);
            if (client == null)
                throw new KeyNotFoundException("Client non trouvée");
            _clientsRepos.DeleteClient(id);
        }

        public int CountClient()
        {
            return _clientsRepos.GetClientsAll().Count;
        }

        public Client? SignIn(ClientSignINViewModel model)
        {
            return _clientsRepos.GetByEmailAndPassword(
                model.Email,
                model.Password
            );
        }

    }
}