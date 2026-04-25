
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_SH.Entity
{
    [Table("Produits")]
    public class Produit
    {
        [Key]
        public int Id { get; set; }
        public string Nom_Produit { get; set; } = string.Empty;

        public string Image_Produit { get; set; } = string.Empty;
        public double Prix_unitaire { get; set; }
        public int StockProduit { get; set; }

        [ForeignKey(nameof(Categorie))]
        public int CategorieId { get; set; }
        public string Description { get; set; } = string.Empty;
        public virtual  Categorie Categorie { get; set; }

        
    }
}
