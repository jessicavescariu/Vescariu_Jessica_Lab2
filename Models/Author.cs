using System.ComponentModel.DataAnnotations;

namespace Vescariu_Jessica_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        // Relație: un author poate avea multe cărți
        public ICollection<Book>? Books
        {
            get; set;
        }
        public string FullName => FirstName + " " + LastName;

    }
}
