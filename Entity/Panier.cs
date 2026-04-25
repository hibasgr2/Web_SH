using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_SH.Entity
{
    public class Panier
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; set; }

        public ICollection<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();

        public virtual Client Client { get; set; }
    }


}
