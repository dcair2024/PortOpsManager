using System.ComponentModel.DataAnnotations;

namespace PortOpsManager.Web.Models;

public class Vessel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(7)]
    public string IMO { get; set; } = string.Empty;

    [StringLength(30)]
    public string Voyage { get; set; } = string.Empty;

    [StringLength(50)]
    public string Flag { get; set; } = string.Empty;

    [StringLength(50)]
    public string Type { get; set; } = string.Empty;

    public decimal Deadweight { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}