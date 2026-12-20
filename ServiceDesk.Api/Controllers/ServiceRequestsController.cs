using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceRequestsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ServiceRequestsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceRequest>>> GetAll()
        => await _db.ServiceRequests.Include(r => r.Equipment).ToListAsync();

    [HttpGet("open")]
    public async Task<ActionResult<IEnumerable<ServiceRequest>>> GetOpen()
        => await _db.ServiceRequests
            .Include(r => r.Equipment)
            .Where(r => r.Status != "Closed")
            .ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceRequest>> GetById(int id)
    {
        var item = await _db.ServiceRequests
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<ServiceRequest>> Create(ServiceRequest request)
    {
        request.CreatedAt = DateTime.UtcNow;
        _db.ServiceRequests.Add(request);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ServiceRequest request)
    {
        if (id != request.Id) return BadRequest();

        var existing = await _db.ServiceRequests.FindAsync(id);
        if (existing is null) return NotFound();

        // Не даём перезаписать дату создания
        request.CreatedAt = existing.CreatedAt;

        _db.Entry(existing).CurrentValues.SetValues(request);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ServiceRequests.FindAsync(id);
        if (item is null) return NotFound();

        _db.ServiceRequests.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}