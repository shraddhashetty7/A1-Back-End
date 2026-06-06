using Microsoft.AspNetCore.Mvc;
using A1_BackEnd.Models;
using A1_BackEnd.Services;

namespace A1_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly JsonFileService _jsonService;

        public UserController(JsonFileService jsonService)
        {
            _jsonService = jsonService;
        }

        // 🔹 GET
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _jsonService.ReadData<User>();
            return Ok(users);
        }

        // 🔥 POST
        [HttpPost]
        public IActionResult AddUser(User newUser)
        {
            var users = _jsonService.ReadData<User>();

            newUser.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;

            users.Add(newUser);

            _jsonService.WriteData(users);

            return Ok(newUser);
        }

        // 🔷 PUT
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User updatedUser)
        {
            var users = _jsonService.ReadData<User>();

            var existingUser = users.FirstOrDefault(u => u.Id == id);

            if (existingUser == null)
                return NotFound("User not found");

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;

            _jsonService.WriteData(users);

            return Ok(existingUser);
        }
        // 🔷 Delete
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var users = _jsonService.ReadData<User>();

            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound("User not found");

            users.Remove(user);

            _jsonService.WriteData(users);

            return Ok("User deleted successfully");
        }
    }
}