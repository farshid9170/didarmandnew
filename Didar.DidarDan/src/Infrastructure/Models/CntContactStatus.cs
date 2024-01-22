using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntContactStatus
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid ContactId { get; set; }

    public DateTime LastTrackingTime { get; set; }

    public short StayInTouch { get; set; }

    public bool HasTracking { get; set; }

    public short Pin { get; set; }

    public DateTime MuteTrackingUntil { get; set; }

    public string MuteTrackingReason { get; set; } = null!;

    public DateTime NextTrackingTime { get; set; }

    public int? TrackingNoteCount { get; set; }

    public virtual CntContact Contact { get; set; } = null!;
}
