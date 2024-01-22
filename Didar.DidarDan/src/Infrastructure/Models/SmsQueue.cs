using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsQueue
{
    public long Id { get; set; }

    public long ProviderNumberId { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid CreatorId { get; set; }

    public DateTime SendOn { get; set; }

    public string Body { get; set; } = null!;

    public Guid MessageCode { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public bool IsBulk { get; set; }

    public short FailedCount { get; set; }

    public bool IsProcessed { get; set; }
}
