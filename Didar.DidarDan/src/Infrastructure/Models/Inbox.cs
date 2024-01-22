using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Inbox
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string SenderNumber { get; set; } = null!;

    public string Body { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public long ProviderNumberId { get; set; }
}
