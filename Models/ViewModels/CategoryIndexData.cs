using System.Collections.Generic;
using Vescariu_Jessica_Lab2.Models;

namespace Vescariu_Jessica_Lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
