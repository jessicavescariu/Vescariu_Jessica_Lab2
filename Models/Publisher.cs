using System.ComponentModel.DataAnnotations;

namespace Vescariu_Jessica_Lab2.Models
{
    public class Publisher
    {
        // Constructorul gol: Inițializează colecția!
        public Publisher()
        {
            Books = new List<Book>(); // <<-- Adaugă această linie
        }
        public int Id { get; set; }
        [Display(Name = "Publisher Name")]
        public string? PublisherName { get; set; }
        public ICollection<Book>? Books { get; set; } //navigation property

    }
}
