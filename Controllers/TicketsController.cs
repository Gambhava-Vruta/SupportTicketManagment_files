using back_test.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace back_test.Controllers
{
    [ApiController]
    [Route("tickets")]
    public class TicketsController : ControllerBase
    {
        private readonly TicketManagementContext _context;

        public TicketsController(TicketManagementContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> CreateTicket(CreateTicketDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Priority))
                return BadRequest("Priority is required.");

            var priority = dto.Priority.Trim().ToUpper();

            if (priority != "LOW" && priority != "MEDIUM" && priority != "HIGH")
                return BadRequest("priorty must be LOW,MEDIUM,HIGH.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);

            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = priority,
                Status = "OPEN",
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound("this User not found in this");

            return StatusCode(201, new TicketResponseDTO
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt,
                CreatedBy = new UserResponseDTO
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt,
                    Role = new RoleDto
                    {
                        Id = user.Role.Id,
                        Name = user.Role.Name
                    }
                },
                AssignedTo = null
            });
        }
        [HttpGet]
        [Authorize(Roles = "MANAGER,SUPPORT,USER")]
        public async Task<IActionResult> GetTickets()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var tickets = await _context.Tickets
                .ToListAsync();

            var users = await _context.Users
                .Include(u => u.Role)
                .ToListAsync();

            var result = tickets.Select(t => new TicketResponseDTO
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                CreatedAt = t.CreatedAt,
                CreatedBy = users
                    .Where(u => u.Id == t.CreatedBy)
                    .Select(u => new UserResponseDTO
                    {
                        Id = u.Id,
                        Name = u.Name,
                        Email = u.Email,
                        CreatedAt = u.CreatedAt,
                        Role = new RoleDto
                        {
                            Id = u.Role.Id,
                            Name = u.Role.Name
                        }
                    })
                    .FirstOrDefault()!,
                AssignedTo = t.AssignedTo == null ? null :
                    users
                    .Where(u => u.Id == t.AssignedTo)
                    .Select(u => new UserResponseDTO
                    {
                        Id = u.Id,
                        Name = u.Name,
                        Email = u.Email,
                        CreatedAt = u.CreatedAt,
                        Role = new RoleDto
                        {
                            Id = u.Role.Id,
                            Name = u.Role.Name
                        }
                    })
                    .FirstOrDefault()
            }).ToList();

            return Ok(result);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }

        [HttpPatch("{id}/assign")]
        [Authorize(Roles = "MANAGER,SUPPORT")]

        public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketDTO dto)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
                return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId);
            if (user == null)
                return BadRequest("User not found");

            ticket.AssignedTo = user.Id;
            await _context.SaveChangesAsync();

            var result = new
            {
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.Priority,
                ticket.CreatedBy,  
                AssignedTo = user.Id,
                ticket.CreatedAt
            };

            return Ok(result);
        }
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "MANAGER,SUPPORT")]

        public async Task<IActionResult> UpdateTicketStatus(int id, [FromBody] UpdateTicketStatusDTO dto)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Status))
                return BadRequest("Status is required");

            ticket.Status = dto.Status;
            await _context.SaveChangesAsync();

            var result = new
            {
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.Priority,
                ticket.CreatedBy,       
                ticket.AssignedTo,     
                ticket.CreatedAt
            };

            return Ok(result);
        }

       


    }
}