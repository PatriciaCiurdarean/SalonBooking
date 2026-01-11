using System.ComponentModel.DataAnnotations;

namespace SalonBooking.Models
{
    public class Stylist
    {
        public int ID { get; set; }
        [Required, Display(Name = "Nume Stilist")]
        public string FirstName { get; set; }
        [Required, Display(Name = "Prenume Stilist")]
        public string LastName { get; set; }

        [Display(Name = "Specializare")]
        public string Specialization { get; set; } // Ex: Hairstylist, Nail Artist

        [Display(Name = "Nume Complet")]
        public string FullName => $"{FirstName} {LastName}";

        public ICollection<Appointment>? Appointments { get; set; }
    }
}