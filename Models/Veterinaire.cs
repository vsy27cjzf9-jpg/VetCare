using System.ComponentModel.DataAnnotations;

namespace VetCareApp.Models;

public class Veterinaire : Personne
{
    [Required, StringLength(30)]
    public string Matricule { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Specialite { get; set; } = string.Empty;

    public ICollection<Consultation> Consultations { get; set; }
        = new List<Consultation>();
}