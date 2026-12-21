using VetCareApp.Models;

namespace VetCareApp.Data;

public static class DbInitializer
{
    public static void Initialize(VetCareDbContext context)
    {
        if (context.Personnes.Any() ||
            context.Animaux.Any() ||
            context.Consultations.Any())
            return;

        var p1 = new Proprietaire
        {
            Nom = "Alami",
            Prenom = "Sara",
            Telephone = "0612345678",
            Email = "sara@example.com",
            Adresse = "Rabat",
            DateInscription = DateTime.Today
        };

        var p2 = new Proprietaire
        {
            Nom = "Amrani",
            Prenom = "Youssef",
            Telephone = "0623456789",
            Email = "youssef@example.com",
            Adresse = "Casablanca",
            DateInscription = DateTime.Today
        };

        var v1 = new Veterinaire
        {
            Nom = "Bennani",
            Prenom = "Amine",
            Telephone = "0634567890",
            Email = "amine@example.com",
            Matricule = "VET001",
            Specialite = "Chirurgie"
        };

        var v2 = new Veterinaire
        {
            Nom = "Idrissi",
            Prenom = "Salma",
            Telephone = "0645678901",
            Email = "salma@example.com",
            Matricule = "VET002",
            Specialite = "Medecine generale"
        };

        var a1 = new Animal
        {
            Nom = "Max",
            Espece = "Chien",
            Race = "Labrador",
            DateNaissance = DateTime.Today.AddYears(-3),
            Poids = 25,
            NumeroPuce = "PUCE001",
            Proprietaire = p1
        };

        var a2 = new Animal
        {
            Nom = "Luna",
            Espece = "Chat",
            Race = "Persan",
            DateNaissance = DateTime.Today.AddYears(-2),
            Poids = 4.5,
            NumeroPuce = "PUCE002",
            Proprietaire = p1
        };

        var a3 = new Animal
        {
            Nom = "Coco",
            Espece = "Lapin",
            DateNaissance = DateTime.Today.AddYears(-1),
            Poids = 2,
            Proprietaire = p2
        };

        var c1 = new Consultation
        {
            Animal = a1,
            Veterinaire = v1,
            DateHeure = DateTime.Today.AddHours(10),
            Motif = "Vaccination",
            Statut = StatutConsultation.Planifiee,
            CoutTotal = 0
        };

        var c2 = new Consultation
        {
            Animal = a2,
            Veterinaire = v2,
            DateHeure = DateTime.Today.AddHours(9),
            Motif = "Controle medical",
            Diagnostic = "Animal en bonne sante",
            Traitement = "Vitamines",
            Statut = StatutConsultation.Terminee,
            CoutTotal = 250
        };

        var c3 = new Consultation
        {
            Animal = a3,
            Veterinaire = v1,
            DateHeure = DateTime.Today.AddHours(15),
            Motif = "Consultation generale",
            Statut = StatutConsultation.Annulee,
            CoutTotal = 0
        };

        context.Proprietaires.AddRange(p1, p2);
        context.Veterinaires.AddRange(v1, v2);
        context.Animaux.AddRange(a1, a2, a3);
        context.Consultations.AddRange(c1, c2, c3);

        context.SaveChanges();
    }
}