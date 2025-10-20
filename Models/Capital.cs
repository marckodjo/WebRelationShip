using System.ComponentModel.DataAnnotations.Schema;

namespace WebRelationShip.Models;

public class Capital
{
    public int Id { get; set; }
    public string Name { get; set; }


    // Clé étrangère vers Country
    [ForeignKey("Country")]
    public int CountryId { get; set; }


    // Propriété de navigation vers le pays
    public Country Country { get; set; } = null!;

}
