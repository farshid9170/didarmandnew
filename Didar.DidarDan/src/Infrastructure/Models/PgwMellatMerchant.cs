using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PgwMellatMerchant
{
    public Guid Id { get; set; }

    public long TerminalId { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool IsEnabled { get; set; }
}
