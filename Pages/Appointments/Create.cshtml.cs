using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SalonBooking.Data;
using SalonBooking.Models;
using SalonBooking.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace SalonBooking.Pages.Appointments
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly SalonContext _context;

        public CreateModel(SalonContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            string userEmail = User.Identity.Name;
            var currentClient = _context.Client.FirstOrDefault(c => c.Email == userEmail);

            if (currentClient != null)
            {
                ViewData["ClientID"] = new SelectList(new List<Client> { currentClient }, "ID", "Email");
            }
            else
            {
                ViewData["ClientID"] = new SelectList(_context.Client, "ID", "Email");
            }

            var stylists = _context.Stylist.Select(s => new {
                ID = s.ID,
                FullName = s.FirstName + " " + s.LastName + " (" + s.Specialization + ")"
            }).ToList();

            ViewData["StylistID"] = new SelectList(stylists, "ID", "FullName");

            PopulateAssignedServiceData();
            return Page();
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public List<AssignedServiceData> AssignedServiceDataList;

        public void PopulateAssignedServiceData()
        {
            var allServices = _context.Service;
            AssignedServiceDataList = new List<AssignedServiceData>();
            foreach (var service in allServices)
            {
                AssignedServiceDataList.Add(new AssignedServiceData
                {
                    ServiceID = service.ID,
                    Name = service.Name + " (" + service.Price + " RON)",
                    Assigned = false,
                    Category = service.Category
                });
            }
        }

        public async Task<IActionResult> OnPostAsync(string[] selectedServices)
        {
            //progr la fix sau juma
            if (Appointment.AppointmentDate.Minute != 0 && Appointment.AppointmentDate.Minute != 30)
            {
                ModelState.AddModelError("Appointment.AppointmentDate", "Programările se pot face doar la oră fixă (ex: 10:00) sau la și jumătate (ex: 10:30).");
            }

            //salon deschis intre 8 si 8
            if (Appointment.AppointmentDate.Hour < 8 || Appointment.AppointmentDate.Hour >= 20)
            {
                ModelState.AddModelError("Appointment.AppointmentDate", "Salonul este deschis doar între orele 08:00 și 20:00.");
            }

            //nu putem fc progr in trecut
            if (Appointment.AppointmentDate < DateTime.Now)
            {
                ModelState.AddModelError("Appointment.AppointmentDate", "Nu poți face o programare în trecut.");
            }

            //verif daca stilistul e ocup
            var isOccupied = await _context.Appointment
                .AnyAsync(a => a.StylistID == Appointment.StylistID &&
                               a.AppointmentDate == Appointment.AppointmentDate);

            if (isOccupied)
            {
                ModelState.AddModelError("Appointment.AppointmentDate", "Acest stilist are deja o programare la ora selectată. Te rugăm să alegi alt interval.");
            }

            if (!ModelState.IsValid)
            {
                OnGet();
                return Page();
            }

            //obiect final pt salvare 
            var newAppointment = new Appointment
            {
                AppointmentDate = Appointment.AppointmentDate,
                ClientID = Appointment.ClientID,
                StylistID = Appointment.StylistID,
                AppointmentServices = new List<AppointmentService>()
            };

            if (selectedServices != null)
            {
                foreach (var service in selectedServices)
                {
                    newAppointment.AppointmentServices.Add(new AppointmentService
                    {
                        ServiceID = int.Parse(service)
                    });
                }
            }

            _context.Appointment.Add(newAppointment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}