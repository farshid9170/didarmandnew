using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Deal
{
    public long Id { get; set; }

    public Guid DealId { get; set; }

    public Guid KeepInTouchBizDomainId { get; set; }

    public byte DealType { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime ModifiedOn { get; set; }

    public virtual CrmDeal DealNavigation { get; set; } = null!;
}
