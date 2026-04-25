using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Web_SH.Entity
{
    public class LigneCommande
    {
       

        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Produit))]
        public int ProduitId { get; set; }

        public int Quantite { get; set; }
        public double PrixUnitaire { get; set; }

       
        public virtual Produit Produit { get; set; }
    }
}
