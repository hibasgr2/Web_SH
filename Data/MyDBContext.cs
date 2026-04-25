using Microsoft.EntityFrameworkCore;

using Web_SH.Entity;

namespace Web_SH.Data
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options)
        : base(options)
        {
        }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Commande> Commandes { get; set; }

        public DbSet<Panier> Paniers { get; set; }
        public DbSet<LigneCommande> LigneCommandes { get; set; }

        public DbSet<Livreur> Livreurs { get; set; }
        public DbSet<Produit> Produits { get; set; }
       

    }
}
