using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class TicketingAttachment
{
    public int Id { get; set; }

    public string FileName { get; set; } = null!;

    public string Title { get; set; } = null!;

    public Guid? CommentId { get; set; }

    public DateTime RegisterTime { get; set; }

    public bool IsDeleted { get; set; }
}
