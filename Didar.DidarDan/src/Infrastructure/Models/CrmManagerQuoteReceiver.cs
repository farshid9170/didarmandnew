using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmManagerQuoteReceiver
{
    public Guid ManagerQuoteId { get; set; }

    public Guid ReceiverId { get; set; }

    public bool IsReceiverRead { get; set; }

    public string Response { get; set; } = null!;

    public DateTime ResponseTime { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsManagerRead { get; set; }

    public virtual CrmManagerQuote ManagerQuote { get; set; } = null!;
}
