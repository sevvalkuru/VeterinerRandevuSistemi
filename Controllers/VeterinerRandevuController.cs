using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevuSistemi.Data;
using VeterinerRandevuSistemi.Models;

namespace VeterinerRandevuSistemi.Controllers;

[Authorize(Roles = "Veteriner")]
public class VeterinerRandevuController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public VeterinerRandevuController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Giriş yapan aktif veterineri bul
    private async Task<Veteriner?> AktifVeterineriGetir()
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId == null)
        {
            return null;
        }

        return await _context.Veterinerler
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.KullaniciId == kullaniciId &&
                x.AktifMi);
    }

    // Veterinerin kendi randevularını listele
    [HttpGet]
    public async Task<IActionResult> Index(
        RandevuDurumu? durum)
    {
        var veteriner = await AktifVeterineriGetir();

        if (veteriner == null)
        {
            return Forbid();
        }

        var sorgu = _context.Randevular
            .Include(x => x.EvcilHayvan)
                .ThenInclude(x => x.Sahip)
            .Include(x => x.Hizmet)
            .Where(x => x.VeterinerId == veteriner.Id)
            .AsNoTracking();

        if (durum.HasValue)
        {
            sorgu = sorgu.Where(x =>
                x.Durum == durum.Value);
        }

        var randevular = await sorgu
            .OrderByDescending(x => x.BaslangicZamani)
            .ToListAsync();

        ViewBag.VeterinerAdi =
            veteriner.Ad + " " + veteriner.Soyad;

        return View(randevular);
    }

    // Randevu detaylarını görüntüle
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var veteriner = await AktifVeterineriGetir();

        if (veteriner == null)
        {
            return Forbid();
        }

        var randevu = await _context.Randevular
            .Include(x => x.EvcilHayvan)
                .ThenInclude(x => x.Sahip)
            .Include(x => x.Hizmet)
            .Include(x => x.Veteriner)
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.VeterinerId == veteriner.Id);

        if (randevu == null)
        {
            return NotFound();
        }

        return View(randevu);
    }

    // Bekleyen randevuyu onayla
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var veteriner = await AktifVeterineriGetir();

        if (veteriner == null)
        {
            return Forbid();
        }

        var randevu = await _context.Randevular
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.VeterinerId == veteriner.Id);

        if (randevu == null)
        {
            return NotFound();
        }

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] =
                "Yalnızca bekleyen randevular onaylanabilir.";

            return RedirectToAction(nameof(Index));
        }

        var simdi = DateTime.Now;

        if (randevu.BaslangicZamani <= simdi)
        {
            TempData["Hata"] =
                "Başlangıç zamanı geçmiş randevular onaylanamaz.";

            return RedirectToAction(nameof(Index));
        }

        int etkilenen = await _context.Randevular
            .Where(x =>
                x.Id == id &&
                x.VeterinerId == veteriner.Id &&
                x.Veteriner.AktifMi &&
                x.Veteriner.KullaniciId == veteriner.KullaniciId &&
                x.Durum == RandevuDurumu.Bekliyor &&
                x.BaslangicZamani > simdi)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    x => x.Durum,
                    RandevuDurumu.Onaylandi));

        if (etkilenen == 0)
        {
            TempData["Hata"] =
                "Randevu onaylanamadı. Randevu durumu değişmiş olabilir.";

            return RedirectToAction(nameof(Index));
        }

        TempData["Basarili"] =
            "Randevu başarıyla onaylandı.";

        return RedirectToAction(nameof(Index));
    }

    // Bekleyen randevuyu reddet
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        var veteriner = await AktifVeterineriGetir();

        if (veteriner == null)
        {
            return Forbid();
        }

        var randevu = await _context.Randevular
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.VeterinerId == veteriner.Id);

        if (randevu == null)
        {
            return NotFound();
        }

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] =
                "Yalnızca bekleyen randevular reddedilebilir.";

            return RedirectToAction(nameof(Index));
        }

        int etkilenen = await _context.Randevular
            .Where(x =>
                x.Id == id &&
                x.VeterinerId == veteriner.Id &&
                x.Veteriner.AktifMi &&
                x.Veteriner.KullaniciId == veteriner.KullaniciId &&
                x.Durum == RandevuDurumu.Bekliyor)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    x => x.Durum,
                    RandevuDurumu.Reddedildi));

        if (etkilenen == 0)
        {
            TempData["Hata"] =
                "Randevu reddedilemedi. Randevu durumu değişmiş olabilir.";

            return RedirectToAction(nameof(Index));
        }

        TempData["Basarili"] =
            "Randevu başarıyla reddedildi.";

        return RedirectToAction(nameof(Index));
    }

    // Onaylanan randevuyu tamamla
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id)
    {
        var veteriner = await AktifVeterineriGetir();

        if (veteriner == null)
        {
            return Forbid();
        }

        var randevu = await _context.Randevular
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.VeterinerId == veteriner.Id);

        if (randevu == null)
        {
            return NotFound();
        }

        if (randevu.Durum != RandevuDurumu.Onaylandi)
        {
            TempData["Hata"] =
                "Yalnızca onaylanmış randevular tamamlanabilir.";

            return RedirectToAction(nameof(Index));
        }

        var simdi = DateTime.Now;

        if (randevu.BitisZamani > simdi)
        {
            TempData["Hata"] =
                "Randevunun bitiş zamanı henüz gelmemiştir.";

            return RedirectToAction(nameof(Index));
        }

        int etkilenen = await _context.Randevular
            .Where(x =>
                x.Id == id &&
                x.VeterinerId == veteriner.Id &&
                x.Veteriner.AktifMi &&
                x.Veteriner.KullaniciId == veteriner.KullaniciId &&
                x.Durum == RandevuDurumu.Onaylandi &&
                x.BitisZamani <= simdi)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    x => x.Durum,
                    RandevuDurumu.Tamamlandi));

        if (etkilenen == 0)
        {
            TempData["Hata"] =
                "Randevu tamamlanamadı. Randevu durumu değişmiş olabilir.";

            return RedirectToAction(nameof(Index));
        }

        TempData["Basarili"] =
            "Randevu başarıyla tamamlandı. Artık sağlık kaydı oluşturabilirsiniz.";

        return RedirectToAction(nameof(Index));
    }
}