using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ProprietairesController : Controller
{
    private readonly VetCareDbContext _context;

    public ProprietairesController(VetCareDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Proprietaires.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var proprietaire = await _context.Proprietaires
            .Include(p => p.Animaux)
            .ThenInclude(a => a.Consultations)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (proprietaire == null)
            return NotFound();

        ViewBag.TotalRegle = proprietaire.Animaux
            .SelectMany(a => a.Consultations)
            .Where(c => c.Statut == StatutConsultation.Terminee)
            .Sum(c => c.CoutTotal);

        return View(proprietaire);
    }

    public IActionResult Create()
    {
        return View(new Proprietaire());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nom,Prenom,Telephone,Email,Adresse,DateInscription")]
        Proprietaire proprietaire)
    {
        if (!ModelState.IsValid)
            return View(proprietaire);

        _context.Proprietaires.Add(proprietaire);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var proprietaire = await _context.Proprietaires.FindAsync(id);

        if (proprietaire == null)
            return NotFound();

        return View(proprietaire);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Nom,Prenom,Telephone,Email,Adresse,DateInscription")]
        Proprietaire proprietaire)
    {
        if (id != proprietaire.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(proprietaire);

        if (!await _context.Proprietaires.AnyAsync(p => p.Id == id))
            return NotFound();

        _context.Proprietaires.Update(proprietaire);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var proprietaire = await _context.Proprietaires.FindAsync(id);

        if (proprietaire == null)
            return NotFound();

        return View(proprietaire);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var proprietaire = await _context.Proprietaires.FindAsync(id);

        if (proprietaire == null)
            return NotFound();

        try
        {
            _context.Proprietaires.Remove(proprietaire);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ViewBag.Error = "Impossible de supprimer ce propriétaire : des animaux lui sont associés.";
            return View("Delete", proprietaire);
        }

        return RedirectToAction(nameof(Index));
    }
}