using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PendingConfirmationLmsMessage
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid CreatorId { get; set; }

    public int MessageType { get; set; }

    public string From { get; set; } = null!;

    public string To { get; set; } = null!;

    public string Cc { get; set; } = null!;

    public string Bcc { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;

    public string SendingParams { get; set; } = null!;

    public int Folder { get; set; }

    public bool IsRead { get; set; }

    public bool IsStarred { get; set; }

    public string PriceKey { get; set; } = null!;

    public int EstimatedCredit { get; set; }

    public bool IsGroupMessage { get; set; }

    public string ConfirmationCode { get; set; } = null!;

    public bool IsApproved { get; set; }

    public DateTime CreatedDate { get; set; }

    public int ProviderCode { get; set; }

    public DateTime SendDate { get; set; }
}
