
using System.ComponentModel.DataAnnotations;

namespace BirdCatalog.Data.Entities;

public class BirdSighting
{
    public int Id { get; set; }

    [Required]
    public DateTime SightingDate { get; set; }

    [Required]
    public string Location { get; set; } = "";

    public string Notes { get; set; } = "";

    public int Count { get; set; } = 1;

    public int UserId { get; set; }
    public int BirdId { get; set; }

    public User User { get; set; } = null!;
    public Bird Bird { get; set; } = null!;
}