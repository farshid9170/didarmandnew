using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ChtSession
{
    public long Id { get; set; }

    public DateTime StartTime { get; set; }

    /// <summary>
    /// Open=1, Closed=2, Archived=3
    /// </summary>
    public byte Status { get; set; }

    public Guid RequesterUserId { get; set; }

    public Guid RequesterGuestId { get; set; }

    public string RequesterDisplayName { get; set; } = null!;

    public Guid ReplierUserId { get; set; }

    public Guid ReplierGuestId { get; set; }

    public string ReplierDisplayName { get; set; } = null!;

    public string RequesterIp { get; set; } = null!;

    public string ReplierIp { get; set; } = null!;
}
