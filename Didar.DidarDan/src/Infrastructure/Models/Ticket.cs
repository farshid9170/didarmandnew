using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Ticket
{
    public long Id { get; set; }

    public Guid BizdomainId { get; set; }

    public Guid ActivityId { get; set; }

    public Guid UserId { get; set; }

    public Guid CaseId { get; set; }

    public DateTime RegisterDate { get; set; }

    public virtual ICollection<TicketingLog> TicketingLogs { get; set; } = new List<TicketingLog>();
}
