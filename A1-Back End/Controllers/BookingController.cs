using Microsoft.AspNetCore.Mvc;
using A1_BackEnd.Models;
using System.Text.Json;

namespace A1_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly string filePath = "Data/bookings.json";

        // 🔹 GET ALL BOOKINGS
        [HttpGet]
        public IActionResult GetBookings()
        {
            if (!System.IO.File.Exists(filePath))
            {
                return Ok(new List<Booking>());
            }

            var json = System.IO.File.ReadAllText(filePath);

            var bookings = JsonSerializer.Deserialize<List<Booking>>(json)
                           ?? new List<Booking>();

            return Ok(bookings);
        }

        // 🔹 ADD BOOKING
        [HttpPost]
        public IActionResult AddBooking([FromBody] Booking booking)
        {
            if (!System.IO.File.Exists(filePath))
            {
                System.IO.File.WriteAllText(filePath, "[]");
            }

            var json = System.IO.File.ReadAllText(filePath);

            var bookings = JsonSerializer.Deserialize<List<Booking>>(json)
                           ?? new List<Booking>();

            booking.Id = bookings.Count > 0
                ? bookings.Max(b => b.Id) + 1
                : 1;

            booking.Status = "Pending";

            bookings.Add(booking);

            var updatedJson = JsonSerializer.Serialize(
                bookings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            System.IO.File.WriteAllText(filePath, updatedJson);

            return Ok(booking);
        }

        // 🔹 UPDATE BOOKING
        [HttpPut("{id}")]
        public IActionResult UpdateBooking(int id, Booking updatedBooking)
        {
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("No bookings found");
            }

            var json = System.IO.File.ReadAllText(filePath);

            var bookings = JsonSerializer.Deserialize<List<Booking>>(json)
                           ?? new List<Booking>();

            var existingBooking = bookings.FirstOrDefault(b => b.Id == id);

            if (existingBooking == null)
            {
                return NotFound("Booking not found");
            }

            existingBooking.CustomerName = updatedBooking.CustomerName;
            existingBooking.ServiceType = updatedBooking.ServiceType;
            existingBooking.Address = updatedBooking.Address;
            existingBooking.BookingDate = updatedBooking.BookingDate;
            existingBooking.ProblemDescription = updatedBooking.ProblemDescription;
            existingBooking.Status = updatedBooking.Status;

            existingBooking.TechnicianId = updatedBooking.TechnicianId;
            existingBooking.TechnicianName = updatedBooking.TechnicianName;

            var updatedJson = JsonSerializer.Serialize(
                bookings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            System.IO.File.WriteAllText(filePath, updatedJson);

            return Ok(existingBooking);
        }

        // 🔹 DELETE BOOKING
        [HttpDelete("{id}")]
        public IActionResult DeleteBooking(int id)
        {
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("No bookings found");
            }

            var json = System.IO.File.ReadAllText(filePath);

            var bookings = JsonSerializer.Deserialize<List<Booking>>(json)
                           ?? new List<Booking>();

            var booking = bookings.FirstOrDefault(b => b.Id == id);

            if (booking == null)
            {
                return NotFound("Booking not found");
            }

            bookings.Remove(booking);

            var updatedJson = JsonSerializer.Serialize(
                bookings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            System.IO.File.WriteAllText(filePath, updatedJson);

            return Ok("Booking deleted successfully");
        }
    }
}