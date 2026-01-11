using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonBooking.Models
{
    public class Service
    {
        public int ID { get; set; }
        [Required, Display(Name = "Categorie")]
        public string Category { get; set; }
        [Required, Display(Name = "Denumire Serviciu")]
        public string Name { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [Display(Name = "Durată (minute)")]
        public int Duration { get; set; }

        public ICollection<AppointmentService>? AppointmentServices { get; set; }
    }
}