using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vescariu_Jessica_Lab2.Data;
using Vescariu_Jessica_Lab2.Models;

namespace Vescariu_Jessica_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Vescariu_Jessica_Lab2.Data.Vescariu_Jessica_Lab2Context _context;

        public IndexModel(Vescariu_Jessica_Lab2.Data.Vescariu_Jessica_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book.ToListAsync();
        }
    }
}
