using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Threading.Tasks;
using Vescariu_Jessica_Lab2.Models;

namespace Vescariu_Jessica_Lab2.Data

{
    public class Vescariu_Jessica_Lab2Context : DbContext
    {
        // 1. Constructorul NECESAR pentru Scaffolding
        public Vescariu_Jessica_Lab2Context(DbContextOptions<Vescariu_Jessica_Lab2Context>options)
        {
        }
        // 2. Constructorul pe care îl folosește aplicația (cu opțiuni)
        public Vescariu_Jessica_Lab2Context (DbContextOptions<Vescariu_Jessica_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Vescariu_Jessica_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Vescariu_Jessica_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Vescariu_Jessica_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Vescariu_Jessica_Lab2.Models.Author> Authors { get; set; } = default!;
        public DbSet<Vescariu_Jessica_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Vescariu_Jessica_Lab2.Models.AssignedCategoryData> AssignedCategoryData { get; set; } = default!;
        public DbSet<Vescariu_Jessica_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;

    }
}