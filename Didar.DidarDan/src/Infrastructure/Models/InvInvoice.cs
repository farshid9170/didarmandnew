using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class InvInvoice
{
    public Guid Id { get; set; }

    public long Number { get; set; }

    public Guid BuyerId { get; set; }

    public Guid SellerId { get; set; }

    public string? BuyerDescription { get; set; }

    public string? SellerDescription { get; set; }

    public DateTime RegisterDate { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public int TaxPrice { get; set; }

    public string? TaxDescription { get; set; }

    public int? DiscountPrice { get; set; }

    public virtual ICollection<InvInvoiceItem> InvInvoiceItems { get; set; } = new List<InvInvoiceItem>();
}
