namespace SalonBooking.Models.ViewModels
{
    public class AssignedServiceData
    {
        public int ServiceID { get; set; }
        public string Name { get; set; }
        public bool Assigned { get; set; }
        public string Category { get; set; }
        public int Duration { get; set; }
    }
}