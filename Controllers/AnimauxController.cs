using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class AnimauxController : Controller
{
    private readonly VetCareDbContext _context;

    public AnimauxController(VetCareDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? recherche, string? espece)
    {
        var animaux = _context.Animaux
            .Include(a => a.Proprietaire)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            animaux = animaux.Where(a =>
                a.Nom.Contains(recherche) ||
                (a.NumeroPuce != null &&
                 a.NumeroPuce.Contains(recherche)));
        }

        if (!string.IsNullOrWhiteSpace(espece))
        {
            animaux = animaux.Where(a => a.Espece == espece);
        }

        ViewBag.Especes = new SelectList(
            await _context.Animaux
                .Select(a => a.Espece)
                .Distinct()
                .OrderBy(e => e)
                .ToListAsync(), espece);

        ViewBag.Recherche = recherche;
        ViewBag.Espece = espece;

        return View(await animaux.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var animal = await _context.Animaux
            .Include(a => a.Proprietaire)
            .Include(a => a.Consultations
                .OrderByDescending(c => c.DateHeure))
            .ThenInclude(c => c.Veterinaire)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (animal == null)
            return NotFound();

        return View(animal);
    }

    private async Task ChargerProprietaires(int? id = null)
    {
        ViewBag.ProprietaireId = new SelectList(
            await _context.Proprietaires.ToListAsync(),
            "Id", "NomComplet", id);
    }

    public async Task<IActionResult> Create()
    {
        await ChargerProprietaires();

        return View(new Animal
        {
            DateNaissance = DateTime.Today
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nom,Espece,Race,DateNaissance,Poids,NumeroPuce,ProprietaireId")]
        Animal animal)
    {
        animal.NumeroPuce = string.IsNullOrWhiteSpace(animal.NumeroPuce)
            ? null : animal.NumeroPuce.Trim();

        if (animal.NumeroPuce != null &&
            await _context.Animaux.AnyAsync(a =>
                a.NumeroPuce == animal.NumeroPuce))
        {
            ModelState.AddModelError("NumeroPuce",
                "Ce numéro de puce existe déjà.");
        }

        if (animal.DateNaissance > DateTime.Today)
            ModelState.AddModelError("DateNaissance",
                "La date de naissance est invalide.");

        if (!await _context.Proprietaires.AnyAsync(p =>
            p.Id == animal.ProprietaireId))
        {
            ModelState.AddModelError("ProprietaireId",
                "Propriétaire invalide.");
        }

        if (ModelState.IsValid)
        {
            _context.Animaux.Add(animal);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await ChargerProprietaires(animal.ProprietaireId);

        return View(animal);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var animal = await _context.Animaux.FindAsync(id);

        if (animal == null)
            return NotFound();

        await ChargerProprietaires(animal.ProprietaireId);

        return View(animal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Nom,Espece,Race,DateNaissance,Poids,NumeroPuce,ProprietaireId")]
        Animal animal)
    {
        if (id != animal.Id)
            return BadRequest();

        animal.NumeroPuce = string.IsNullOrWhiteSpace(animal.NumeroPuce)
            ? null : animal.NumeroPuce.Trim();

        if (animal.NumeroPuce != null &&
            await _context.Animaux.AnyAsync(a =>
                a.NumeroPuce == animal.NumeroPuce && a.Id != id))
        {
            ModelState.AddModelError("NumeroPuce",
                "Ce numéro de puce existe déjà.");
        }

        if (animal.DateNaissance > DateTime.Today)
            ModelState.AddModelError("DateNaissance",
                "La date de naissance est invalide.");

        if (!await _context.Proprietaires.AnyAsync(p =>
            p.Id == animal.ProprietaireId))
        {
            ModelState.AddModelError("ProprietaireId",
                "Propriétaire invalide.");
        }

        if (ModelState.IsValid)
        {
            if (!await _context.Animaux.AnyAsync(a => a.Id == id))
                return NotFound();

            _context.Animaux.Update(animal);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await ChargerProprietaires(animal.ProprietaireId);

        return View(animal);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var animal = await _context.Animaux
            .Include(a => a.Proprietaire)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (animal == null)
            return NotFound();

        return View(animal);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var animal = await _context.Animaux
            .Include(a => a.Proprietaire)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (animal == null)
            return NotFound();

        try
        {
            _context.Animaux.Remove(animal);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ViewBag.Error = "Impossible de supprimer cet animal : il possède un historique médical.";
            return View("Delete", animal);
        }

        return RedirectToAction(nameof(Index));
    }
}