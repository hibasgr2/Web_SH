using System.ComponentModel.DataAnnotations;

namespace Web_SH.Entity
{
    
    public class Personne
    {
        [Key]
        public int Id { get; set; }
        public string Nom_complet { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NumeroTelephone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string Adresse { get; set; } = string.Empty;
    }
}
