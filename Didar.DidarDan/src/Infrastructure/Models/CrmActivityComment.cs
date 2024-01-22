using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmActivityComment
{
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }

    public Guid UserId { get; set; }

    public string Body { get; set; } = null!;

    public DateTime RegisterDate { get; set; }

    public byte[] Rv { get; set; } = null!;

    public Guid BizdomainId { get; set; }

    public Guid ParentId { get; set; }
}
