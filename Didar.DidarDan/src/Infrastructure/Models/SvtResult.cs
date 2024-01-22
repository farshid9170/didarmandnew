using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SvtResult
{
    public Guid Id { get; set; }

    public Guid? VoteId { get; set; }

    public Guid? UserId { get; set; }

    public string? UserIp { get; set; }

    public string? Comment { get; set; }

    public string? Email { get; set; }

    public DateTime? RegisterTime { get; set; }

    public Guid GuestId { get; set; }

    public string FullName { get; set; } = null!;

    public string MobilePhone { get; set; } = null!;

    public string Province { get; set; } = null!;

    public string Job { get; set; } = null!;

    public string Age { get; set; } = null!;

    public short Gender { get; set; }

    public string TrackingCode { get; set; } = null!;

    public virtual Svtvote? Vote { get; set; }
}
