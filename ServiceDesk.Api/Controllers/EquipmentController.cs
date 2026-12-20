using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipmentController : ControllerBase
{
    private readonly AppDbContext _db;

    public EquipmentController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Equipment>>> GetAll()
        => await _db.Equipment
            .Include(e => e.ServiceRequests)
            .ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Equipment>> GetById(int id)
    {
        var item = await _db.Equipment
            .Include(e => e.ServiceRequests)
            .FirstOrDefaultAsync(e => e.Id == id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<Equipment>> Create(Equipment equipment)
    {
        _db.Equipment.Add(equipment);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = equipment.Id }, equipment);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Equipment equipment)
    {
        if (id != equipment.Id) return BadRequest();

        var exists = await _db.Equipment.AnyAsync(e => e.Id == id);
        if (!exists) return NotFound();

        _db.Entry(equipment).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Equipment.FindAsync(id);
        if (item is null) return NotFound();

        _db.Equipment.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}