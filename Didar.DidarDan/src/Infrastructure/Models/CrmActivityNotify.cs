using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmActivityNotify
{
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }

    public byte Type { get; set; }

    public byte Group { get; set; }

    public string Data { get; set; } = null!;

    public int NotifyOffset { get; set; }

    public DateTime? SentDate { get; set; }

    public byte[] Rv { get; set; } = null!;
}
