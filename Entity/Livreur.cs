using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_SH.Entity
{
    [Table("Livreurs")]
    public class Livreur : Personne
    {
        public String? Matricule { get; set; }
        public int NombreCommandeLivree { get; set; } = 0;
        public bool Disponiblite { get; set; } = true;
        public ICollection<Commande> Commandes { get; set; }


    }
}
