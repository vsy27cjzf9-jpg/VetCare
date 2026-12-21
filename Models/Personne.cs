using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareApp.Models;

public abstract class Personne
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    [Required, Phone]
    public string Telephone { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [NotMapped]
    public string NomComplet => Prenom + " " + Nom;
}