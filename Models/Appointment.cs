using System.ComponentModel.DataAnnotations;

namespace SalonBooking.Models
{
    public class Appointment
    {
        public int ID { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Data și Ora Programării")]
        public DateTime AppointmentDate { get; set; }

        public int? ClientID { get; set; }
        public Client? Client { get; set; }

        public int? StylistID { get; set; }
        public Stylist? Stylist { get; set; }

        //rel many to many catre serv
        public ICollection<AppointmentService>? AppointmentServices { get; set; }
    }
}