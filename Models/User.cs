using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization;

namespace back_test.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int RoleId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<Ticket> TicketAssignedToNavigations { get; set; } = new List<Ticket>();

    public virtual ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();

    public virtual ICollection<Ticket> TicketCreatedByNavigations { get; set; } = new List<Ticket>();

    public virtual ICollection<TicketStatusLog> TicketStatusLogs { get; set; } = new List<TicketStatusLog>();
}
public class LoginDTO
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
public class UserResponseDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public RoleDto Role { get; set; } = null!;

    [JsonPropertyName("created_at")]
    public DateTime? CreatedAt { get; set; }
}
public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class CreateUserDTO
{

    public string Name { get; set; } 

    public string Email { get; set; } 


    public string Password { get; set; }

    public string Role { get; set; } = null!;
}