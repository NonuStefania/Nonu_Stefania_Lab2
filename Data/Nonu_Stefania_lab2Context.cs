using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Nonu_Stefania_lab2.Models;

namespace Nonu_Stefania_lab2.Data
{
    public class Nonu_Stefania_lab2Context : DbContext
    {
        public Nonu_Stefania_lab2Context (DbContextOptions<Nonu_Stefania_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Nonu_Stefania_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Nonu_Stefania_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Nonu_Stefania_lab2.Models.Author> Authors { get; set; } = default!;
    }
}
