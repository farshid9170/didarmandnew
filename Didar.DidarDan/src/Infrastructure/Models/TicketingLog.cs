using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class TicketingLog
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public Guid BizDomainId { get; set; }

    public int? CategoryId { get; set; }

    public long? TicketId { get; set; }

    public int? ItemId { get; set; }

    public DateTime CreatedOn { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual Category? Category { get; set; }

    public virtual Ticketing? Item { get; set; }

    public virtual Ticket? Ticket { get; set; }

    public virtual Prmuser User { get; set; } = null!;
}
