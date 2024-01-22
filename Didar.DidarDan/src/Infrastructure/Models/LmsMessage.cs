using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LmsMessage
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public int Type { get; set; }

    public string From { get; set; } = null!;

    public string To { get; set; } = null!;

    public string Cc { get; set; } = null!;

    public string Bcc { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;

    public string SendingParams { get; set; } = null!;

    public int Folder { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsRead { get; set; }

    public DateTime SendDate { get; set; }

    public bool IsSendStarted { get; set; }

    public bool IsStarred { get; set; }

    public string PriceKey { get; set; } = null!;

    public int EstimatedCredit { get; set; }

    public string InternalNumber { get; set; } = null!;

    public bool IsGroupMessage { get; set; }

    public string ExternalNumber { get; set; } = null!;

    public Guid CreatorId { get; set; }

    public virtual ICollection<LmsReceiver> LmsReceivers { get; set; } = new List<LmsReceiver>();

    public virtual ICollection<SmsUrlResponse> SmsUrlResponses { get; set; } = new List<SmsUrlResponse>();
}
