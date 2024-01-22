using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BnkCurrencyRateHistory
{
    public Guid CurrencyId { get; set; }

    public DateTime Date { get; set; }

    public int SellPrice { get; set; }

    public int PurchasePrice { get; set; }

    public virtual BnkCurrencyItem Currency { get; set; } = null!;
}
