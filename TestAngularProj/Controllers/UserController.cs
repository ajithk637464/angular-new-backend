using Microsoft.AspNetCore.Mvc;
using TestAngularProj.Models;

namespace TestAngularProj.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {
        private static readonly List<User> UsersList = new()
        {
            new User { Id = 1, Name = "Ajith", Email = "ajith@mail.com", Role = "Admin" },
            new User { Id = 2, Name = "John", Email = "john@mail.com", Role = "User" },
            new User { Id = 3, Name = "Sara", Email = "sara@mail.com", Role = "Manager" },
            new User { Id = 3, Name = "Sara", Email = "sara@mail.com", Role = "Manageresddddwdwdw" }

        };

        [HttpGet("GetAllUsers")]
        public IActionResult GetAllUsers()
        {
            return Ok(UsersList);
        }

        [HttpPost("AddNewUser")]
        public IActionResult AddNewUser(User user)
        {
            UsersList.Add(user);
            return Ok(user.Id);
        }

        [HttpPost("GetUserById/{id}")]
        public IActionResult GetUserById(int id)
        {
            return Ok(UsersList.Where(u => u.Id == id).FirstOrDefault());
        }

        [HttpGet("UpdateUser")]
        public IActionResult UpdateUser(User user)
        {
            var updatedUser  = UsersList.Where(u => u.Id == user.Id).FirstOrDefault();
            if (updatedUser != null)
            {
                updatedUser.Name = user.Name;
                updatedUser.Email = user.Email;
                updatedUser.Role = user.Role;
            }
            else
                return BadRequest("User not found");
            return Ok(updatedUser.Id);
        }

        [HttpDelete("DeleteUser/{id}")]
        public IActionResult DeleteUser(int id)
        {
            int removedUserId = 0;
            var userToRemove = UsersList.Where(u => u.Id == id).FirstOrDefault();
            if (userToRemove != null)
            {
                UsersList.Remove(userToRemove);
                removedUserId = userToRemove.Id;
            }
            return Ok(removedUserId);
        }
    }
}
