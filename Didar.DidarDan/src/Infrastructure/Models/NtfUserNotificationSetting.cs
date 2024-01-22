using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class NtfUserNotificationSetting
{
    public string NotificationTypeKey { get; set; } = null!;

    public Guid UserId { get; set; }

    public bool ViaBubble { get; set; }

    public byte ViaEmail { get; set; }

    public bool ViaSms { get; set; }

    public bool ViaPopup { get; set; }
}
