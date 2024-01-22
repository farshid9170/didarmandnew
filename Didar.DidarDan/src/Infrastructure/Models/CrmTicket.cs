using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmTicket
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid OwnerId { get; set; }

    public Guid ContactId { get; set; }

    public byte? Status { get; set; }

    public string Title { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public DateTime? CompletedTime { get; set; }

    public bool IsDeleted { get; set; }

    public Guid? TicketGroupId { get; set; }

    public DateTime LastedUpdate { get; set; }

    public string Description { get; set; } = null!;

    public bool IsNew { get; set; }

    public bool IsUpdated { get; set; }

    public bool SendSms { get; set; }
}
