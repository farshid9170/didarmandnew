using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LogEntry
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public short Type { get; set; }

    public Guid SubSystemId { get; set; }

    public int EventId { get; set; }

    public Guid UserId { get; set; }

    public string Ip { get; set; } = null!;

    public string Url { get; set; } = null!;

    public Guid SiteId { get; set; }

    public string Domain { get; set; } = null!;

    public string Section { get; set; } = null!;

    public string Module { get; set; } = null!;

    public string ModuleInstanceId { get; set; } = null!;

    public int Priority { get; set; }

    public string ExtendedProperties { get; set; } = null!;

    public byte[]? Data { get; set; }

    public DateTime ExpirationTime { get; set; }

    public string Category { get; set; } = null!;

    public DateTime TimeStamp { get; set; }
}
