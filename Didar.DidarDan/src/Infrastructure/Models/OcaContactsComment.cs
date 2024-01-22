using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class OcaContactsComment
{
    public Guid CommenterId { get; set; }

    public Guid ContactId { get; set; }

    public string? Title { get; set; }

    public string? Body { get; set; }

    public string? Attachments { get; set; }

    public DateTime? RegisterDateTime { get; set; }

    public DateTime? LastModifyDateTime { get; set; }

    public string? Summary { get; set; }

    public int? CommentStatus { get; set; }

    public Guid Id { get; set; }

    public virtual OcaContact Contact { get; set; } = null!;
}
