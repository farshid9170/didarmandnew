using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PgwSamanPayment
{
    public Guid Id { get; set; }

    public string RefNum { get; set; } = null!;

    public string State { get; set; } = null!;

    public short VerifyTryCount { get; set; }

    public int VerifyResult { get; set; }
}
