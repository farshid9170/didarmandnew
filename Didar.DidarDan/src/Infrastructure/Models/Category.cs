using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Category
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int? ParentId { get; set; }

    public virtual ICollection<TicketingLog> TicketingLogs { get; set; } = new List<TicketingLog>();

    public virtual ICollection<Ticketing> Ticketings { get; set; } = new List<Ticketing>();
}
