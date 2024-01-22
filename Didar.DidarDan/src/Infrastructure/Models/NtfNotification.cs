using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class NtfNotification
{
    public Guid Id { get; set; }

    public string NotificationTypeKey { get; set; } = null!;

    public Guid ReceiverId { get; set; }

    public DateTime RegisterDateTime { get; set; }

    public bool IsRead { get; set; }

    public byte EmailStatus { get; set; }

    public string RawTitle { get; set; } = null!;

    public string RawDescription { get; set; } = null!;

    public Guid MergeId { get; set; }

    public string Parameters { get; set; } = null!;

    public string RawLink { get; set; } = null!;

    public string RawPicture { get; set; } = null!;

    public string RawMobileDescription { get; set; } = null!;

    public bool ShowInMobile { get; set; }

    public string RawMobileTitle { get; set; } = null!;

    public Guid BizDomainId { get; set; }

    public Guid RelatedItemId { get; set; }

    public Guid SenderId { get; set; }

    public string? DynamicData { get; set; }
}
