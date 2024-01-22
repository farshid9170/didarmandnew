using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmCallLog
{
    public Guid Id { get; set; }

    public string CallId { get; set; } = null!;

    public Guid BizdomainId { get; set; }

    public Guid? UserId { get; set; }

    public short Type { get; set; }

    public string Data { get; set; } = null!;

    public bool IsRead { get; set; }

    public string Payload { get; set; } = null!;

    public DateTime RegisterTime { get; set; }
}
