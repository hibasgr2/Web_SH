namespace Web_SH.Models
{
    public class LivreurSignupViewModel
    {
        public int Id { get; set; }
        public string Nom_complet { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Adresse { get; set; } = string.Empty;
        public string NumeroTelephone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
