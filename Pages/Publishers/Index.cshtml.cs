using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Nonu_Stefania_lab2.Data;
using Nonu_Stefania_lab2.Models;

namespace Nonu_Stefania_lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Nonu_Stefania_lab2.Data.Nonu_Stefania_lab2Context _context;

        public IndexModel(Nonu_Stefania_lab2.Data.Nonu_Stefania_lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Publisher = await _context.Publisher.ToListAsync();
        }
    }
}
