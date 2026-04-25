using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Web_SH.Data;
using Web_SH.Entity;



namespace Web_SH.Repos
{
    public class ClientsRepos
    {
        public readonly MyDBContext _dbContext;
		private readonly IPasswordHasher<Client> _passwordHasher = new PasswordHasher<Client>();


		public ClientsRepos(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<Client> GetClientsAll()
        {
            return _dbContext.Clients.ToList();
        }

        public Client? GetClient(int id)
        {
            return _dbContext.Clients.Find(id);
        }

        public void UpdateClient(Client Client)
        {
            _dbContext.Clients.Update(Client);
            _dbContext.SaveChanges();
        }

        public void DeleteClient(int id)
        {
            var client = _dbContext.Clients.Find(id);
            if (client != null)
            {
                _dbContext.Clients.Remove(client);
                _dbContext.SaveChanges();
            }
        }

        public void AddClient(Client Client)
        {
            _dbContext.Clients.Add(Client);
            _dbContext.SaveChanges();
        }

        public Client? GetByEmailAndPassword(string email, string password)
        {
			var client = _dbContext.Clients.FirstOrDefault(c => c.Email == email);

			if (client != null && _passwordHasher.VerifyHashedPassword(client, client.Password, password)
				== PasswordVerificationResult.Success)
			{
				return client;
			}


			return null;
		}
    }
}
