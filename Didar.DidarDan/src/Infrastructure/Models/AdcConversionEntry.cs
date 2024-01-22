using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AdcConversionEntry
{
    public Guid Id { get; set; }

    public string Provider { get; set; } = null!;

    public string UserAction { get; set; } = null!;

    public DateTime TimeStamp { get; set; }

    public Guid SiteId { get; set; }

    public Guid UserId { get; set; }

    public string Url { get; set; } = null!;

    public string Ip { get; set; } = null!;

    public Guid SessionId { get; set; }

    public string Zone { get; set; } = null!;

    public string Parameters { get; set; } = null!;
}
