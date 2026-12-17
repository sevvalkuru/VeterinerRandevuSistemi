using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevuSistemi.Data;
using VeterinerRandevuSistemi.Models;

namespace VeterinerRandevuSistemi.Controllers;

[Authorize(Roles = "Uye,Veteriner,Admin")]
public class EvcilHayvanController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public EvcilHayvanController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Üye kendi hayvanlarını, Veteriner kendi hastalarını, Admin tümünü listeler
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId == null)
        {
            return Challenge();
        }

        IQueryable<EvcilHayvan> sorgu = _context.EvcilHayvanlar
            .AsNoTracking();

        if (User.IsInRole("Admin"))
        {
            // Admin tüm evcil hayvanları görür
        }
        else if (User.IsInRole("Veteriner"))
        {
            var veteriner = await _context.Veterinerler
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.KullaniciId == kullaniciId);

            if (veteriner == null)
            {
                return View(new List<EvcilHayvan>());
            }

            var randevuHayvanIds = _context.Randevular
                .Where(x => x.VeterinerId == veteriner.Id)
                .Select(x => x.EvcilHayvanId);

            var muayeneHayvanIds = _context.MuayeneKayitlari
                .Where(x => x.Randevu.VeterinerId == veteriner.Id)
                .Select(x => x.Randevu.EvcilHayvanId);

            sorgu = sorgu.Where(x =>
                randevuHayvanIds.Contains(x.Id) ||
                muayeneHayvanIds.Contains(x.Id));
        }
        else
        {
            sorgu = sorgu.Where(x => x.SahipId == kullaniciId);
        }

        var hayvanlar = await sorgu
            .OrderBy(x => x.Ad)
            .ToListAsync();

        return View(hayvanlar);
    }

    // Hayvan ekleme formu
    [HttpGet]
    [Authorize(Roles = "Uye")]
    public IActionResult Create()
    {
        return View(new EvcilHayvan
        {
            DogumTarihi = DateTime.Today
        });
    }

    // Yeni hayvan kaydetme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Uye")]
    public async Task<IActionResult> Create(
        [Bind("Ad,Tur,Irk,DogumTarihi,Kilo")]
        EvcilHayvan hayvan)
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId == null)
        {
            return Challenge();
        }

        hayvan.SahipId = kullaniciId;

        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        ModelState.Remove(nameof(EvcilHayvan.Sahip));

        if (hayvan.DogumTarihi.Date > DateTime.Today ||
            hayvan.DogumTarihi == DateTime.MinValue)
        {
            ModelState.AddModelError(
                nameof(EvcilHayvan.DogumTarihi),
                "Geçerli bir doğum tarihi giriniz.");
        }

        if (!ModelState.IsValid)
        {
            return View(hayvan);
        }

        _context.EvcilHayvanlar.Add(hayvan);

        await _context.SaveChangesAsync();

        TempData["Basarili"] =
            "Evcil hayvan başarıyla kaydedildi.";

        return RedirectToAction(nameof(Index));
    }

    // Hayvan düzenleme formu
    [HttpGet]
    [Authorize(Roles = "Uye")]
    public async Task<IActionResult> Edit(int id)
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId == null)
        {
            return Challenge();
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.SahipId == kullaniciId);

        if (hayvan == null)
        {
            return NotFound();
        }

        return View(hayvan);
    }

    // Hayvan bilgilerini güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Uye")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Ad,Tur,Irk,DogumTarihi,Kilo")]
        EvcilHayvan model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId == null)
        {
            return Challenge();
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.SahipId == kullaniciId);

        if (hayvan == null)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        ModelState.Remove(nameof(EvcilHayvan.Sahip));

        if (model.DogumTarihi.Date > DateTime.Today ||
            model.DogumTarihi == DateTime.MinValue)
        {
            ModelState.AddModelError(
                nameof(EvcilHayvan.DogumTarihi),
                "Geçerli bir doğum tarihi giriniz.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        hayvan.Ad = model.Ad;
        hayvan.Tur = model.Tur;
        hayvan.Irk = model.Irk;
        hayvan.DogumTarihi = model.DogumTarihi;
        hayvan.Kilo = model.Kilo;

        await _context.SaveChangesAsync();

        TempData["Basarili"] =
            "Evcil hayvan bilgileri başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    // Hayvan silme onay ekranı
    [HttpGet]
    [Authorize(Roles = "Uye")]
    public async Task<IActionResult> Delete(int id)
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId == null)
        {
            return Challenge();
        }

        var hayvan = await _context.EvcilHayvanlar
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.SahipId == kullaniciId);

        if (hayvan == null)
        {
            return NotFound();
        }

        return View(hayvan);
    }

    // Hayvan silme işlemi
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Uye")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId == null)
        {
            return Challenge();
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.SahipId == kullaniciId);

        if (hayvan == null)
        {
            return NotFound();
        }

        bool randevuVar = await _context.Randevular
            .AnyAsync(x => x.EvcilHayvanId == id);

        bool asiKaydiVar = await _context.AsiKayitlari
            .AnyAsync(x => x.EvcilHayvanId == id);

        if (randevuVar || asiKaydiVar)
        {
            TempData["Hata"] =
                "Bu hayvana ait randevu veya sağlık kayıtları " +
                "bulunduğu için silme işlemi yapılamaz.";

            return RedirectToAction(nameof(Index));
        }

        _context.EvcilHayvanlar.Remove(hayvan);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Hata"] =
                "Hayvan silinemedi. Bağlı kayıtlar bulunmaktadır.";

            return RedirectToAction(nameof(Index));
        }

        TempData["Basarili"] =
            "Evcil hayvan başarıyla silindi.";

        return RedirectToAction(nameof(Index));
    }
}