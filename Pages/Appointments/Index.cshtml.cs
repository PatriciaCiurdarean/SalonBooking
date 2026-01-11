using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;
using Microsoft.AspNetCore.Authorization;

namespace SalonBooking.Pages.Appointments
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly SalonBooking.Data.SalonContext _context;

        public IndexModel(SalonBooking.Data.SalonContext context)
        {
            _context = context;
        }

        public IList<Appointment> Appointment { get; set; } = default!;

        public async Task OnGetAsync()
        {
            //luam email celui logat
            string userEmail = User.Identity.Name;

            var appointmentsQuery = _context.Appointment
                .Include(a => a.Client)
                .Include(a => a.Stylist)
                .AsQueryable();

            //daca clientul nu e adm,filtrăm rezultatele să fie doar ale lui
            if (!User.IsInRole("Admin"))
            {
                appointmentsQuery = appointmentsQuery.Where(a => a.Client.Email == userEmail);
            }

            //clientul vede lista lui iar adm tot
            Appointment = await appointmentsQuery.ToListAsync();
        }
    }
}