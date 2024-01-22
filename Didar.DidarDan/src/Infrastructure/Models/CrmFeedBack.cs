using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmFeedBack
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid OwnerId { get; set; }

    public Guid ContactId { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime FeedBackTime { get; set; }

    public string Description { get; set; } = null!;

    public byte Type { get; set; }

    public bool IsRegisterd { get; set; }
}
