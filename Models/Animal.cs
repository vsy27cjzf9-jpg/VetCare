using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareApp.Models;

public class Animal
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Espece { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Race { get; set; }

    [DataType(DataType.Date)]
    public DateTime DateNaissance { get; set; }

    [Range(0.01, 10000)]
    public double Poids { get; set; }

    [StringLength(50)]
    public string? NumeroPuce { get; set; }

    [Range(1, int.MaxValue)]
    public int ProprietaireId { get; set; }

    public Proprietaire? Proprietaire { get; set; }

    public ICollection<Consultation> Consultations { get; set; }
        = new List<Consultation>();

    [NotMapped]
    public string Age
    {
        get
        {
            DateTime aujourdHui = DateTime.Today;

            int mois = (aujourdHui.Year - DateNaissance.Year) * 12
                       + aujourdHui.Month - DateNaissance.Month;

            if (DateNaissance.Day > aujourdHui.Day)
                mois--;

            mois = Math.Max(0, mois);

            return $"{mois / 12} an(s) et {mois % 12} mois";
        }
    }
}
