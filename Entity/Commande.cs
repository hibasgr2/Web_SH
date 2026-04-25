using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_SH.Entity
{

    public enum EtatCommande
    {
        En_attente,
        Livree
    }
    public class Commande
    {
        [Key]
        public int Id { get; set; }
        public string Numero_Commande { get; set; } = string.Empty;

        public string Adresse { get; set; } = string.Empty;

        [ForeignKey(nameof(Livreur))]
        public int LivreurId { get; set; }


        [ForeignKey(nameof(Client))]
        public int ClientId { get; set; }
        public double TotalCommande { get; set; }
        public EtatCommande Etat {  get; set; }

        public DateTime DateCommande { get; set; } = DateTime.Now;

        // Lazy Loading = le produit n’est chargé que quand tu écris commande.Produit
        public virtual Livreur Livreur { get; set; }

        public virtual Client Client{ get; set; }

        public virtual ICollection<LigneCommande> LignesCommande { get; set; }
       = new List<LigneCommande>();

    }
}
