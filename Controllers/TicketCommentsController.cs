using back_test.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace back_test.Controllers
{
    [ApiController]
    [Route("")]
    [Authorize(Roles = "MANAGER,SUPPORT,USER")]
    public class TicketCommentsController : ControllerBase
    {
        private readonly TicketManagementContext _context;

        public TicketCommentsController(TicketManagementContext context)
        {
            _context = context;
        }

        [HttpPost("tickets/{ticketId}/comments")]
        public async Task<IActionResult> AddComment(int ticketId, [FromBody] AddCommentDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
            if (ticket == null)
                return NotFound();

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("User ID claim not found");
            if (!int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized("Invalid user ID");

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return Unauthorized("User not found");

            var comment = new TicketComment
            {
                TicketId = ticketId,
                UserId = userId,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            var result = new TicketCommentResponseDTO
            {
                Id = comment.Id,
                Comment = comment.Comment,
                CreatedAt = comment.CreatedAt,
                User = new UserResponseDTO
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
                }
            };

            return CreatedAtAction(nameof(GetComments), new { ticketId }, result);
        }

        [HttpGet("tickets/{ticketId}/comments")]
        public async Task<IActionResult> GetComments(int ticketId)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
            if (ticket == null) return NotFound();

            var comments = await _context.TicketComments
                .Where(c => c.TicketId == ticketId)
                .Include(c => c.User)
                .ThenInclude(u => u.Role)
                .Select(c => new TicketCommentResponseDTO
                {
                    Id = c.Id,
                    Comment = c.Comment,
                    CreatedAt = c.CreatedAt,
                    User = new UserResponseDTO
                    {
                        Id = c.User.Id,
                        Name = c.User.Name,
                        Email = c.User.Email,
                        CreatedAt = c.User.CreatedAt,
                        Role = new RoleDto
                        {
                            Id = c.User.Role.Id,
                            Name = c.User.Role.Name
                        }
                    }
                })
                .ToListAsync();

            return Ok(comments);
        }

        [HttpPatch("comments/{id}")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> EditComment(int id, [FromBody] EditCommentDTO dto)
        {
            var comment = await _context.TicketComments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("User ID claim not found");
            if (!int.TryParse(userIdClaim.Value, out int currentUserId))
                return Unauthorized("Invalid user ID");

            var currentUserRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(currentUserRole)) return Unauthorized("User role not found");

            if (comment.UserId != currentUserId && currentUserRole != "MANAGER")
                return Forbid();

            if (string.IsNullOrWhiteSpace(dto.Comment))
                return BadRequest("Comment cannot be empty");

            comment.Comment = dto.Comment;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                comment.Id,
                comment.Comment,
                comment.UserId,
                comment.CreatedAt
            });
        }

        [HttpDelete("comments/{id}")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.TicketComments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("User ID claim not found");
            if (!int.TryParse(userIdClaim.Value, out int currentUserId))
                return Unauthorized("Invalid user ID");

            var currentUserRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(currentUserRole)) return Unauthorized("User role not found");

            if (comment.UserId != currentUserId && currentUserRole != "MANAGER")
                return Forbid();

            _context.TicketComments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}