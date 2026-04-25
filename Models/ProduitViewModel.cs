using System.ComponentModel.DataAnnotations.Schema;
using Web_SH.Entity;

namespace Web_SH.Models
{
    public class ProduitViewModel
    {
        public int Id { get; set; }
        public string Nom_Produit { get; set; } = string.Empty;
        public IFormFile? ImageFile { get; set; }
        public string Image_Produit { get; set; } = string.Empty;
        public double Prix_unitaire { get; set; }
        public int CategorieId { get; set; }

        public Categorie Categorie { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<Categorie> Categories { get; set; }

        public int StockProduit { get; set; }

        
    }
}
