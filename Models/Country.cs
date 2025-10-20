namespace WebRelationShip.Models;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; }


    // Propriété de navigation vers la capitale
    public Capital? Capital { get; set; }

}
