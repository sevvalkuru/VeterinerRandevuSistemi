using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevuSistemi.Data;
using VeterinerRandevuSistemi.DTOs;

namespace VeterinerRandevuSistemi.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/uzmanliklar")]
public class UzmanliklarApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UzmanliklarApiController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/uzmanliklar
    [HttpGet]
    public async Task<IActionResult> GetUzmanliklar()
    {
        var uzmanliklar = await _context.Uzmanliklar
            .AsNoTracking()
            .OrderBy(x => x.Ad)
            .Select(x => new UzmanlikDto
            {
                Id = x.Id,
                Ad = x.Ad,
                Aciklama = x.Aciklama
            })
            .ToListAsync();

        return Ok(uzmanliklar);
    }
}
