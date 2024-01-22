using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BnkCurrencyItem
{
    public Guid Id { get; set; }

    public string Abbrevation { get; set; } = null!;

    public string Symbol { get; set; } = null!;

    public string? RssTitle { get; set; }

    public string? SellColor { get; set; }

    public string? PurchaseColor { get; set; }

    public virtual ICollection<BnkCurrencyRateHistory> BnkCurrencyRateHistories { get; set; } = new List<BnkCurrencyRateHistory>();
}
