using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PgwManualMerchantDatum
{
    public Guid Id { get; set; }

    public bool IsEnabled { get; set; }

    public string AccountsData { get; set; } = null!;
}
