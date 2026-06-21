namespace A1_BackEnd.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public required string CustomerName { get; set; }
        public required string ServiceType { get; set; }
        public required string Address { get; set; }
        public DateTime BookingDate { get; set; }
        public required string ProblemDescription { get; set; }
        public string Status { get; set; } = "Pending";

        public int? TechnicianId { get; set; }

        public string? TechnicianName { get; set; }
    }
}