using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Models;
using Microsoft.AspNetCore.Authorization;

namespace SalonBooking.Pages.Stylists
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        private readonly SalonBooking.Data.SalonContext _context;

        public IndexModel(SalonBooking.Data.SalonContext context)
        {
            _context = context;
        }

        public IList<Stylist> Stylist { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Stylist = await _context.Stylist.ToListAsync();
        }
    }
}