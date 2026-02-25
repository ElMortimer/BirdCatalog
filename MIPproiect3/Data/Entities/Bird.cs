using System.ComponentModel.DataAnnotations;

namespace BirdCatalog.Data.Entities;

public class Bird
{
    public int? Id { get; set; }

    [Required]
    public string CommonName { get; set; } = "";
    public string ScientificName { get; set; } = "";
    public string Description { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int? CategoryId { get; set; }

    public ICollection<BirdSighting> Sightings { get; set; } = new List<BirdSighting>();
}