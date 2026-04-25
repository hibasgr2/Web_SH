using Web_SH.Entity;

namespace Web_SH.Models
{
    public class LivreurViewModel
    {
        public Livreur Livreur { get; set; }
        public List<Commande> Commandes { get; set; }
    }
}
