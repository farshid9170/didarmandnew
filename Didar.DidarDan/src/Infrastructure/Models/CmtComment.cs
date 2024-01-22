using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CmtComment
{
    public Guid Id { get; set; }

    public Guid? ItemId { get; set; }

    public Guid CommenterId { get; set; }

    public Guid? ReplierId { get; set; }

    public DateTime RegisterDateTime { get; set; }

    public DateTime ReplyDateTime { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Website { get; set; } = null!;

    public string Body { get; set; } = null!;

    public string Reply { get; set; } = null!;

    public int Privacy { get; set; }

    public bool IsVerified { get; set; }

    public string Field1 { get; set; } = null!;

    public string Field2 { get; set; } = null!;

    public string Field3 { get; set; } = null!;

    public string Field4 { get; set; } = null!;

    public bool IsRead { get; set; }

    public byte Type { get; set; }
}
