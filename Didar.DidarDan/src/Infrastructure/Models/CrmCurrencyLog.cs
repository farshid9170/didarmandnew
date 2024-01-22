using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmCurrencyLog
{
    public long Id { get; set; }

    public long CurrencyId { get; set; }

    public DateTime OccurrenceDate { get; set; }

    public decimal ChangedToRate { get; set; }

    public Guid UserId { get; set; }

    public Guid BizDomainId { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual CrmCurrency Currency { get; set; } = null!;

    public virtual Prmuser User { get; set; } = null!;
}
