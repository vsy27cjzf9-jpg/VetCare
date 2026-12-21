using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ConsultationsController : Controller
{
    private readonly VetCareDbContext _context;

    public ConsultationsController(VetCareDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var consultations = await _context.Consultations
            .Include(c => c.Animal)
            .ThenInclude(a => a!.Proprietaire)
            .Include(c => c.Veterinaire)
            .OrderByDescending(c => c.DateHeure)
            .ToListAsync();

        return View(consultations);
    }

    public async Task<IActionResult> Details(int id)
    {
        var consultation = await _context.Consultations
            .Include(c => c.Animal)
            .ThenInclude(a => a!.Proprietaire)
            .Include(c => c.Veterinaire)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consultation == null)
            return NotFound();

        return View(consultation);
    }

    private async Task ChargerListes(
        int? animalId = null, int? veterinaireId = null)
    {
        ViewBag.AnimalId = new SelectList(
            await _context.Animaux.ToListAsync(),
            "Id", "Nom", animalId);

        ViewBag.VeterinaireId = new SelectList(
            await _context.Veterinaires.ToListAsync(),
            "Id", "NomComplet", veterinaireId);
    }

    // Planification GET
    public async Task<IActionResult> Create()
    {
        await ChargerListes();

        return View(new Consultation());
    }

    // Planification POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("AnimalId,VeterinaireId,DateHeure,Motif")]
        Consultation consultation)
    {
        consultation.Statut = StatutConsultation.Planifiee;
        consultation.CoutTotal = 0;
        consultation.Diagnostic = null;
        consultation.Traitement = null;

        if (!await _context.Animaux.AnyAsync(a =>
            a.Id == consultation.AnimalId))
        {
            ModelState.AddModelError("AnimalId", "Animal invalide.");
        }

        if (!await _context.Veterinaires.AnyAsync(v =>
            v.Id == consultation.VeterinaireId))
        {
            ModelState.AddModelError("VeterinaireId",
                "Vétérinaire invalide.");
        }

        if (ModelState.IsValid)
        {
            _context.Consultations.Add(consultation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await ChargerListes(
            consultation.AnimalId,
            consultation.VeterinaireId);

        return View(consultation);
    }

    // Clôture GET
    public async Task<IActionResult> Cloturer(int id)
    {
        var consultation = await _context.Consultations
            .Include(c => c.Animal)
            .Include(c => c.Veterinaire)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consultation == null)
            return NotFound();

        if (consultation.Statut != StatutConsultation.Planifiee)
        {
            TempData["Error"] = "Cette consultation est verrouillée.";

            return RedirectToAction(nameof(Index));
        }

        return View(consultation);
    }

    // Clôture POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cloturer(
        int id, string? diagnostic,
        string? traitement, decimal? coutTotal)
    {
        var consultation = await _context.Consultations
            .Include(c => c.Animal)
            .Include(c => c.Veterinaire)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consultation == null)
            return NotFound();

        if (consultation.Statut != StatutConsultation.Planifiee)
        {
            TempData["Error"] = "Cette consultation est verrouillée.";

            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(diagnostic))
            ModelState.AddModelError("Diagnostic",
                "Le diagnostic est obligatoire.");
        else if (diagnostic.Length > 2000)
            ModelState.AddModelError("Diagnostic",
                "Le diagnostic est trop long.");

        if (string.IsNullOrWhiteSpace(traitement))
            ModelState.AddModelError("Traitement",
                "Le traitement est obligatoire.");
        else if (traitement.Length > 2000)
            ModelState.AddModelError("Traitement",
                "Le traitement est trop long.");

        if (coutTotal == null || coutTotal < 0 ||
            coutTotal > 9999999999.99m)
        {
            ModelState.AddModelError("CoutTotal",
                "Le coût doit être positif ou nul et valide.");
        }

        consultation.Diagnostic = diagnostic;
        consultation.Traitement = traitement;
        consultation.CoutTotal = coutTotal ?? 0;

        if (!ModelState.IsValid)
            return View(consultation);

        var lignes = await _context.Consultations
            .Where(c => c.Id == id &&
                c.Statut == StatutConsultation.Planifiee)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(c => c.Diagnostic, diagnostic)
                .SetProperty(c => c.Traitement, traitement)
                .SetProperty(c => c.CoutTotal, coutTotal.Value)
                .SetProperty(c => c.Statut,
                    StatutConsultation.Terminee));

        if (lignes == 0)
            TempData["Error"] = "Cette consultation est déjà verrouillée.";
        else
            TempData["Success"] = "Consultation clôturée avec succès.";

        return RedirectToAction(nameof(Index));
    }

    // Annulation POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        if (!await _context.Consultations.AnyAsync(c => c.Id == id))
            return NotFound();

        var lignes = await _context.Consultations
            .Where(c => c.Id == id &&
                c.Statut == StatutConsultation.Planifiee)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(c => c.Statut,
                    StatutConsultation.Annulee));

        if (lignes == 0)
            TempData["Error"] = "Cette consultation est verrouillée.";
        else
            TempData["Success"] = "Consultation annulée.";

        return RedirectToAction(nameof(Index));
    }
}