using CarService.Api.Dtos;
using CarService.Api.Pricing;
using CarService.DAL.Data;
using CarService.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarService.Api.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IServicePriceCalculator _priceCalculator;

    public ServicesController(AppDbContext db, IServicePriceCalculator priceCalculator)
    {
        _db = db;
        _priceCalculator = priceCalculator;
    }

    // GET /api/services
    [HttpGet]
    public async Task<ActionResult<List<ServiceDto>>> GetAll(CancellationToken ct)
    {
        return await _db.Services
            .OrderBy(s => s.Code)
            .Select(s => s.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/services/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceDto>> GetById(int id, CancellationToken ct)
    {
        var service = await _db.Services.FindAsync([id], ct);
        return service is null ? NotFound() : service.ToDto();
    }

    // GET /api/services/by-code/EN-001
    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<ServiceDto>> GetByCode(string code, CancellationToken ct)
    {
        string normalizedCode = code.Trim().ToUpperInvariant();

        var service = await _db.Services
            .FirstOrDefaultAsync(s => s.Code.ToUpper() == normalizedCode, ct);

        return service is null ? NotFound() : service.ToDto();
    }

    // GET /api/services/5/estimate
    [HttpGet("{id:int}/estimate")]
    public async Task<ActionResult<object>> GetEstimate(int id, CancellationToken ct)
    {
        var service = await _db.Services.FindAsync([id], ct);
        if (service is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            service.Id,
            service.Code,
            service.Name,
            BasePrice = service.Price,
            PriceWithVat = _priceCalculator.CalculateWithVat(service.Price),
            Summary = _priceCalculator.FormatPriceSummary(service.Code, service.Price, service.NormHours)
        });
    }

    // POST /api/services
    [HttpPost]
    public async Task<ActionResult<ServiceDto>> Create(SaveServiceDto dto, CancellationToken ct)
    {
        string normalizedCode = dto.Code.Trim().ToUpperInvariant();

        if (await _db.Services.AnyAsync(s => s.Code.ToUpper() == normalizedCode, ct))
        {
            return Conflict($"Послуга з кодом «{normalizedCode}» уже існує.");
        }

        var service = new Service
        {
            ServiceCategoryId = dto.ServiceCategoryId,
            Code = normalizedCode,
            Name = dto.Name.Trim(),
            Price = dto.Price,
            NormHours = dto.NormHours
        };

        _db.Services.Add(service);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = service.Id }, service.ToDto());
    }

    // PUT /api/services/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveServiceDto dto, CancellationToken ct)
    {
        var service = await _db.Services.FindAsync([id], ct);
        if (service is null)
        {
            return NotFound();
        }

        string normalizedCode = dto.Code.Trim().ToUpperInvariant();

        if (await _db.Services.AnyAsync(s => s.Id != id && s.Code.ToUpper() == normalizedCode, ct))
        {
            return Conflict($"Послуга з кодом «{normalizedCode}» уже існує.");
        }

        service.ServiceCategoryId = dto.ServiceCategoryId;
        service.Code = normalizedCode;
        service.Name = dto.Name.Trim();
        service.Price = dto.Price;
        service.NormHours = dto.NormHours;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/services/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var service = await _db.Services.FindAsync([id], ct);
        if (service is null)
        {
            return NotFound();
        }

        _db.Services.Remove(service);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}