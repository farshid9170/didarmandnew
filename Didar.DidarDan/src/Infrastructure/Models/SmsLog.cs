using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsLog
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Body { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public Guid CreatorId { get; set; }

    public Guid MessageCode { get; set; }

    public DateTime? DeliveryTime { get; set; }

    public string From { get; set; } = null!;

    public string? PersianResponseMessage { get; set; }

    public string? ResponseMessage { get; set; }

    public DateTime SentTime { get; set; }

    public int Status { get; set; }

    public string To { get; set; } = null!;

    public string? TrackingNumber { get; set; }

    public bool IsBulk { get; set; }

    public long? PersonDidarId { get; set; }

    public long? ProviderNumberId { get; set; }
}
