namespace SalonBooking.Models
{
    public class AppointmentService
    {
        public int ID { get; set; }
        public int AppointmentID { get; set; }
        public Appointment Appointment { get; set; }
        public int ServiceID { get; set; }
        public Service Service { get; set; }
    }
}