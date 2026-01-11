using System.ComponentModel.DataAnnotations;

namespace SalonBooking.Models
{
    public class Client
    {
        public int ID { get; set; }
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Telefonul trebuie să înceapă cu 0 și să aibă 10 cifre.")]
        public string Phone { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}