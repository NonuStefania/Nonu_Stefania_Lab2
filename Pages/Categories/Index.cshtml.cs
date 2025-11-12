using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Nonu_Stefania_lab2.Data;
using Nonu_Stefania_lab2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nonu_Stefania_lab2.Pages.Categories
{
    
    public class IndexModel : PageModel
    {
        private readonly Nonu_Stefania_lab2.Data.Nonu_Stefania_lab2Context _context;

        public IndexModel(Nonu_Stefania_lab2.Data.Nonu_Stefania_lab2Context context)
        {
            _context = context;
        }
       
        public IList<Category> Category { get;set; } = default!;
        public IEnumerable<Book>? Books { get; set; }
        public int? SelectedCategoryID { get; set; }
        public async Task OnGetAsync(int? id)
        {
            Category = await _context.Category.AsNoTracking().ToListAsync();

            if (id != null)
            {
                SelectedCategoryID = id.Value;
                var booksQuery = _context.Book
                                    .Include(b => b.Author)
                                    .Where(b => b.BookCategories.Any(bc => bc.CategoryID == id.Value));

                Books = await booksQuery.ToListAsync();
            }
        }
    }
}
