using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SsoLog
{
    public Guid Id { get; set; }

    public DateTime LogTime { get; set; }

    public Guid UserId { get; set; }

    public string Ip { get; set; } = null!;

    public byte Action { get; set; }

    public Guid GuestId { get; set; }

    public int TokenResult { get; set; }
}
