using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareApp.Models;

public class Consultation
{
    public int Id { get; set; }

    [Required]
    public DateTime DateHeure { get; set; } = DateTime.Now;

    [Required, StringLength(500)]
    public string Motif { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Diagnostic { get; set; }

    [StringLength(2000)]
    public string? Traitement { get; set; }

    public StatutConsultation Statut { get; set; }
        = StatutConsultation.Planifiee;

    [Range(typeof(decimal), "0", "9999999999.99")]
    [Column(TypeName = "decimal(12,2)")]
    public decimal CoutTotal { get; set; }

    [Range(1, int.MaxValue)]
    public int AnimalId { get; set; }

    public Animal? Animal { get; set; }

    [Range(1, int.MaxValue)]
    public int VeterinaireId { get; set; }

    public Veterinaire? Veterinaire { get; set; }
}