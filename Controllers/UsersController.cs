using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UserManagementAPI.Models;

namespace UserManagementAPI
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Secure all endpoints in this controller
    public class UsersController : ControllerBase
    {
        // In-memory user store
        private static List<User> users = new();

        /// <summary>
        /// Retrieves all users.
        /// </summary>
        /// <returns>List of users.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers() => users;

        /// <summary>
        /// Retrieves a user by their ID.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <returns>User object if found, otherwise 404.</returns>
        [HttpGet("{id}")]
        public ActionResult<User> GetUserById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            return user is not null ? Ok(user) : NotFound();
        }

        /// <summary>
        /// Creates a new user.
        /// </summary>
        /// <param name="user">User object to create.</param>
        /// <returns>Created user object.</returns>
        [HttpPost]
        public ActionResult<User> CreateUser(User user)
        {
            user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            return Created($"/api/users/{user.Id}", user);
        }

        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <param name="updatedUser">Updated user object.</param>
        /// <returns>Updated user object if found, otherwise 404.</returns>
        [HttpPut("{id}")]
        public ActionResult<User> UpdateUser(int id, User updatedUser)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound();
            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Department = updatedUser.Department;
            return Ok(user);
        }

        /// <summary>
        /// Deletes a user by their ID.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <returns>No content if deleted, otherwise 404.</returns>
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound();
            users.Remove(user);
            return NoContent();
        }
    }
}
