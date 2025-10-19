using System.ComponentModel.DataAnnotations.Schema;

namespace WebRelationShip.Models;

// Classe enfant
public class Book
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int Year { get; set; }

    // Propriété de clé étrangère
    [ForeignKey("Author")]
    public int AuthorId { get; set; }

    // Propriété de navigation vers l'auteur
    public Author Author { get; set; } = null!;

}

