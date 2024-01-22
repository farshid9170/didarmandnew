using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ChtUserSetting
{
    public Guid UserId { get; set; }

    /// <summary>
    /// Offilne=0, Available=1, Away=2,Busy=3, Invisible=4
    /// </summary>
    public byte OnlineStatus { get; set; }

    public string StatusText { get; set; } = null!;

    public bool EnableAutoResponse { get; set; }

    public string AutoResponseMessage { get; set; } = null!;

    public bool EnableSoundAlerts { get; set; }

    public DateTime? LastPresentTime { get; set; }
}
