using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Web_SH.Entity
{
    public class Categorie
    {
        [Key]
        public int Id { get; set; }
        public string Nom {  get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
