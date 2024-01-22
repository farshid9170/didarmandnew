using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class InvInvoiceItem
{
    public Guid Id { get; set; }

    public Guid? InvoiceId { get; set; }

    public string Title { get; set; } = null!;

    public int UnitPrice { get; set; }

    public int Quantity { get; set; }

    public virtual InvInvoice? Invoice { get; set; }
}
