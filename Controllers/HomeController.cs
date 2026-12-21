using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class HomeController : Controller
{
    private readonly VetCareDbContext _context;

    public HomeController(VetCareDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var aujourdHui = DateTime.Today;
        var demain = aujourdHui.AddDays(1);

        var debutMois = new DateTime(
            aujourdHui.Year, aujourdHui.Month, 1);

        var finMois = debutMois.AddMonths(1);

        ViewBag.TotalProprietaires =
            await _context.Proprietaires.CountAsync();

        ViewBag.TotalVeterinaires =
            await _context.Veterinaires.CountAsync();

        ViewBag.TotalAnimaux =
            await _context.Animaux.CountAsync();

        ViewBag.ChiffreAffaires = await _context.Consultations
            .Where(c =>
                c.Statut == StatutConsultation.Terminee &&
                c.DateHeure >= debutMois &&
                c.DateHeure < finMois)
            .SumAsync(c => c.CoutTotal);

        var consultations = await _context.Consultations
            .Include(c => c.Animal)
            .ThenInclude(a => a!.Proprietaire)
            .Include(c => c.Veterinaire)
            .Where(c =>
                c.DateHeure >= aujourdHui &&
                c.DateHeure < demain)
            .OrderBy(c => c.DateHeure)
            .ToListAsync();

        return View(consultations);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}
