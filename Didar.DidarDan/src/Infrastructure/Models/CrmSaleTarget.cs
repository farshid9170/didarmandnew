using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmSaleTarget
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid OwnerId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public long TargetValue { get; set; }

    public DateOnly? SimpleStartDate { get; set; }

    public decimal? ClosedValue { get; set; }
}
