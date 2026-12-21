using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class VeterinairesController : Controller
{
    private readonly VetCareDbContext _context;

    public VeterinairesController(VetCareDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Veterinaires.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var maintenant = DateTime.Now;

        var veterinaire = await _context.Veterinaires
            .Include(v => v.Consultations
                .Where(c => c.DateHeure >= maintenant &&
                    c.Statut != StatutConsultation.Annulee)
                .OrderBy(c => c.DateHeure))
            .ThenInclude(c => c.Animal)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinaire == null)
            return NotFound();

        return View(veterinaire);
    }

    public IActionResult Create()
    {
        return View(new Veterinaire());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nom,Prenom,Telephone,Email,Matricule,Specialite")]
        Veterinaire veterinaire)
    {
        if (await _context.Veterinaires
            .AnyAsync(v => v.Matricule == veterinaire.Matricule))
        {
            ModelState.AddModelError("Matricule",
                "Ce matricule existe déjà.");
        }

        if (!ModelState.IsValid)
            return View(veterinaire);

        _context.Veterinaires.Add(veterinaire);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var veterinaire = await _context.Veterinaires.FindAsync(id);

        if (veterinaire == null)
            return NotFound();

        return View(veterinaire);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Nom,Prenom,Telephone,Email,Matricule,Specialite")]
        Veterinaire veterinaire)
    {
        if (id != veterinaire.Id)
            return BadRequest();

        if (await _context.Veterinaires.AnyAsync(v =>
            v.Matricule == veterinaire.Matricule && v.Id != id))
        {
            ModelState.AddModelError("Matricule",
                "Ce matricule existe déjà.");
        }

        if (!ModelState.IsValid)
            return View(veterinaire);

        if (!await _context.Veterinaires.AnyAsync(v => v.Id == id))
            return NotFound();

        _context.Veterinaires.Update(veterinaire);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var veterinaire = await _context.Veterinaires.FindAsync(id);

        if (veterinaire == null)
            return NotFound();

        return View(veterinaire);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var veterinaire = await _context.Veterinaires.FindAsync(id);

        if (veterinaire == null)
            return NotFound();

        try
        {
            _context.Veterinaires.Remove(veterinaire);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ViewBag.Error = "Impossible de supprimer ce vétérinaire : des consultations lui sont associées.";
            return View("Delete", veterinaire);
        }

        return RedirectToAction(nameof(Index));
    }
}