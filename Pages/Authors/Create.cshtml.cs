using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nonu_Stefania_lab2.Data;
using Nonu_Stefania_lab2.Models;

namespace Nonu_Stefania_lab2.Pages.Authors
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
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "FirstName",
"LastName");
            return Page();
        }

        [BindProperty]
        public Author Authors { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "FirstName",
"LastName");
                return Page();
            }

            _context.Authors.Add(Authors);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
