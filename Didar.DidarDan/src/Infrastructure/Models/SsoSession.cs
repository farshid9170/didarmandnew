using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SsoSession
{
    public Guid Id { get; set; }

    public Guid CommonUserId { get; set; }

    public string Ip { get; set; } = null!;

    public DateTime LastAccessTime { get; set; }

    public bool IsPermanent { get; set; }

    public string UserAgent { get; set; } = null!;

    public string FireBaseToken { get; set; } = null!;

    public DateTime FireBaseMuteUntil { get; set; }
}
