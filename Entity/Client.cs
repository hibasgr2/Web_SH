using System.ComponentModel.DataAnnotations.Schema;

namespace Web_SH.Entity
{
    [Table("Client")]
    public class Client : Personne
    {
       public DateTime DateInscription { get; set; } = DateTime.Now;
    }
}
