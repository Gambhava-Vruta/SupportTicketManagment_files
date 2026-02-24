using System;
using System.Collections.Generic;

namespace back_test.Models;

public partial class TicketComment
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public int UserId { get; set; }

    public string Comment { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
public class AddCommentDTO
{
    public string Comment { get; set; } = null!;
}

public class TicketCommentResponseDTO
{
    public int Id { get; set; }
    public string Comment { get; set; } = null!;
    public UserResponseDTO User { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }
}
public class EditCommentDTO
{
    public string Comment { get; set; } = null!;
}