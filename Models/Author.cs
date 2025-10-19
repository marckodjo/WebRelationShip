namespace WebRelationShip.Models;

// Classe parent
public class Author
{
    public int Id { get; set; }
    public string? Name { get; set; }

    // Collection de navigation vers les livres
    public ICollection<Book> Books { get; } = new List<Book>();

}
