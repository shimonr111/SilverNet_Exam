using Microsoft.AspNetCore.Mvc;
using Template.DTOs;
using Template.Models;
using Template.Repositories.Interfaces;

// IActionResult - an interface that represents the result of a controller action, it's general response interface for all HTTP responses
// We can return object type directly, such as string, but using IActionResult give you flexibility to return different HTTP codes
// Ok() - helper method inherited from ControllerBase, it returns HTTP 200 response (success) with optional data in the body

namespace Template.Controllers
{
    [Route("api/[controller]")] // Define the URL path - [controller] replaced by the controller name without "Controller", e.g api/Users
    [ApiController] // Make this class as an API controller
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _UserRepository;
        private readonly ILogger<UsersController> _logger;

        // Construtor of UsersController
        // Dependencies of IUserRepository and ILogger<UsersController> are injected by the ASP.NET DI Container 
        public UsersController(IUserRepository UserRepository, ILogger<UsersController> logger)
        {
            _UserRepository = UserRepository;
            _logger = logger;
        }

        // ------------ Get all Users ----------------
        // GET: api/Users
        [HttpGet]
        public ActionResult GetAll()
        {
            _logger.LogInformation("Get all Users");
            IEnumerable<User> list = _UserRepository.GetAll();
            if (list == null)
            {
                return NotFound("List not found");
            }
            return Ok(list);
        }

        // ------------ Get specific User ----------------
        // GET: api/Users/{id}
        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            _logger.LogInformation("Get User with id={id}", id);
            User user = _UserRepository.GetById(id);
            if (user == null)
            {
                return NotFound($"Id {id} not found");
            }
            return Ok(user);
        }

        // ------------ Add User ----------------
        // POST: api/Users
        [HttpPost]
        public ActionResult Add(UserDto user)
        {
            _logger.LogInformation("Add new User. First Name={FirstName}, Last Name={LastName}", user.FirstName, user.LastName);
            User User = _UserRepository.Add(user);
            return Created();
        }

        // ------------ Update User ------------
        // route: "api/Users
        [HttpPut]
        public ActionResult UpdateUser(int id, UserDto user)
        {
            _logger.LogInformation("Update User with id: {id}", id);
            if (!_UserRepository.Update(id, user)) return NotFound();
            return Ok("User updated");
        }

        // ------------ Delete User ------------
        // route: "api/Users
        [HttpDelete()]
        public ActionResult DeleteUser(int id)
        {
            _logger.LogInformation("Delete User with id: {id}", id);
            if (!_UserRepository.Delete(id)) return NotFound();
            return Ok("User updated");
        }
    }
}
