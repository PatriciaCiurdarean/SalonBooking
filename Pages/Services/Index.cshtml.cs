using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Models;
using Microsoft.AspNetCore.Authorization;

namespace SalonBooking.Pages.Services
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        private readonly SalonBooking.Data.SalonContext _context;

        public IndexModel(SalonBooking.Data.SalonContext context)
        {
            _context = context;
        }

        public IList<Service> Service { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Service = await _context.Service.ToListAsync();
        }
    }
}