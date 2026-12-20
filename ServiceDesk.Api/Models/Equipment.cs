using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.Models;

public class Equipment
{
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string InventoryNumber { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string Type { get; set; } = string.Empty;
    [MaxLength(20)]
    public string Room { get; set; } = string.Empty;
    [Required]
    public string Status { get; set; } = string.Empty;

    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}