using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class NtflocalizedNotificationType
{
    public string NotificationTypeKey { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string GroupTitle { get; set; } = null!;

    public int Language { get; set; }
}
