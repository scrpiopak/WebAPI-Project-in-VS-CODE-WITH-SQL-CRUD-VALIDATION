using Microsoft.AspNetCore.Mvc;
using EnterpriseERP.APISQL.Models;
using EnterpriseERP.APISQL.Data;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseERP.APISQL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }
        ////////////////// SYNC /////////////////
        /*
        // GET → reads/fetches data from database
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _context.Users.ToList();

            return Ok(users);
        }
        // ADD NEW USER
        // POST → inserts/saves new data into database
        [HttpPost]
        public IActionResult AddUser(User user)
        {
            _context.Users.Add(user);

            _context.SaveChanges();

            return Ok(user);
        }
        */
        ////////////////// ASYNC /////////////////
        // GET → reads/fetches data from database
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();

            return Ok(users);
        }
        // GET BY ID
        // GET → reads/fetches data from database id base
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }
        // ADD NEW USER
        // POST → inserts/saves new data into database
        [HttpPost]
        public async Task<IActionResult> AddUser(User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 404
            }

            await _context.Users.AddAsync(user);

            await _context.SaveChangesAsync();

            return Ok(user);
        }

        // PUT Method
        // UPDATE user data with respect user id
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, User updatedUser)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound("User not found");
            }

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;

            await _context.SaveChangesAsync();

            return Ok(existingUser);
        }
        // DELETE Method
        // DELETE user data with respect user id
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return Ok("User deleted successfully");
        }

    }
}