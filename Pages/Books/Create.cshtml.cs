using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nonu_Stefania_lab2.Data;
using Nonu_Stefania_lab2.Models;

namespace Nonu_Stefania_lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Nonu_Stefania_lab2.Data.Nonu_Stefania_lab2Context _context;

        public CreateModel(Nonu_Stefania_lab2.Data.Nonu_Stefania_lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID",
"PublisherName");
            ViewData["Author"] = new SelectList(_context.Set<Author>(), "ID",
"LastName");
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID",
"PublisherName");
                ViewData["Author"] = new SelectList(_context.Set<Author>(), "ID",
"LastName");
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
