using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PgwMellatPayment
{
    public Guid Id { get; set; }

    public int ResCode { get; set; }

    public string RefId { get; set; } = null!;

    public long SaleOrderId { get; set; }

    public long SaleReferenceId { get; set; }
}
