using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.Models;

public class ServiceRequest
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Priority { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }
}