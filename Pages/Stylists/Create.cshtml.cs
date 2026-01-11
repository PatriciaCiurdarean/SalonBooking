using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SalonBooking.Data;
using SalonBooking.Models;
using Microsoft.AspNetCore.Authorization;

namespace SalonBooking.Pages.Stylists
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly SalonBooking.Data.SalonContext _context;

        public CreateModel(SalonBooking.Data.SalonContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Stylist Stylist { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Stylist.Add(Stylist);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
