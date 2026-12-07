using CarService.Api.Dtos;
using CarService.DAL.Data;
using CarService.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarService.Api.Controllers;

[ApiController]
[Route("api/service-categories")]
public class ServiceCategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ServiceCategoriesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/service-categories
    [HttpGet]
    public async Task<ActionResult<List<ServiceCategoryDto>>> GetAll(CancellationToken ct)
    {
        return await _db.ServiceCategories
            .OrderBy(c => c.Name)
            .Select(c => c.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/service-categories/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceCategoryDto>> GetById(int id, CancellationToken ct)
    {
        var category = await _db.ServiceCategories.FindAsync([id], ct);
        return category is null ? NotFound() : category.ToDto();
    }

    // GET /api/service-categories/5/services
    [HttpGet("{id:int}/services")]
    public async Task<ActionResult<List<ServiceDto>>> GetServices(int id, CancellationToken ct)
    {
        if (!await _db.ServiceCategories.AnyAsync(c => c.Id == id, ct))
        {
            return NotFound();
        }

        return await _db.Services
            .Where(s => s.ServiceCategoryId == id)
            .OrderBy(s => s.Code)
            .Select(s => s.ToDto())
            .ToListAsync(ct);
    }

    // POST /api/service-categories
    [HttpPost]
    public async Task<ActionResult<ServiceCategoryDto>> Create(SaveServiceCategoryDto dto, CancellationToken ct)
    {
        string normalizedName = dto.Name.Trim();

        if (await _db.ServiceCategories.AnyAsync(c => c.Name == normalizedName, ct))
        {
            return Conflict($"Категорія послуг із назвою «{normalizedName}» уже існує.");
        }

        var category = new ServiceCategory
        {
            Name = normalizedName,
            Description = dto.Description?.Trim()
        };

        _db.ServiceCategories.Add(category);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category.ToDto());
    }

    // PUT /api/service-categories/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveServiceCategoryDto dto, CancellationToken ct)
    {
        var category = await _db.ServiceCategories.FindAsync([id], ct);
        if (category is null)
        {
            return NotFound();
        }

        string normalizedName = dto.Name.Trim();

        if (await _db.ServiceCategories.AnyAsync(c => c.Id != id && c.Name == normalizedName, ct))
        {
            return Conflict($"Категорія послуг із назвою «{normalizedName}» уже існує.");
        }

        category.Name = normalizedName;
        category.Description = dto.Description?.Trim();

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/service-categories/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var category = await _db.ServiceCategories.FindAsync([id], ct);
        if (category is null)
        {
            return NotFound();
        }

        _db.ServiceCategories.Remove(category);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}