using Microsoft.AspNetCore.Mvc;
using A1_BackEnd.Models;
using System.Text.Json;

namespace A1_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicianController : ControllerBase
    {
        private readonly string filePath = "Data/technicians.json";

        [HttpGet]
        public IActionResult GetTechnicians()
        {
            if (!System.IO.File.Exists(filePath))
            {
                return Ok(new List<Technician>());
            }

            var json = System.IO.File.ReadAllText(filePath);

            var technicians =
                JsonSerializer.Deserialize<List<Technician>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    })
                ?? new List<Technician>();

            return Ok(technicians);
        }

        [HttpPost]
        public IActionResult AddTechnician([FromBody] Technician technician)
        {
            if (!System.IO.File.Exists(filePath))
            {
                System.IO.File.WriteAllText(filePath, "[]");
            }

            var json = System.IO.File.ReadAllText(filePath);

            var technicians =
                JsonSerializer.Deserialize<List<Technician>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    })
                ?? new List<Technician>();

            technician.Id =
                technicians.Count > 0
                ? technicians.Max(t => t.Id) + 1
                : 1;

            technicians.Add(technician);

            var updatedJson = JsonSerializer.Serialize(
                technicians,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            System.IO.File.WriteAllText(filePath, updatedJson);

            return Ok(technician);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTechnician(
            int id,
            [FromBody] Technician updatedTechnician)
        {
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Technician file not found");
            }

            var json = System.IO.File.ReadAllText(filePath);

            var technicians =
                JsonSerializer.Deserialize<List<Technician>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    })
                ?? new List<Technician>();

            var technician =
                technicians.FirstOrDefault(t => t.Id == id);

            if (technician == null)
            {
                return NotFound("Technician not found");
            }

            technician.Name = updatedTechnician.Name;
            technician.PhoneNumber = updatedTechnician.PhoneNumber;
            technician.Email = updatedTechnician.Email;
            technician.Specialization = updatedTechnician.Specialization;
            technician.Status = updatedTechnician.Status;

            var updatedJson = JsonSerializer.Serialize(
                technicians,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            System.IO.File.WriteAllText(filePath, updatedJson);

            return Ok(technician);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTechnician(int id)
        {
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Technician file not found");
            }

            var json = System.IO.File.ReadAllText(filePath);

            var technicians =
                JsonSerializer.Deserialize<List<Technician>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    })
                ?? new List<Technician>();

            var technician =
                technicians.FirstOrDefault(t => t.Id == id);

            if (technician == null)
            {
                return NotFound("Technician not found");
            }

            technicians.Remove(technician);

            var updatedJson = JsonSerializer.Serialize(
                technicians,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            System.IO.File.WriteAllText(filePath, updatedJson);

            return Ok("Technician deleted successfully");
        }
    }
}