using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PgwManualPayment
{
    public Guid Id { get; set; }

    public string BankTitle { get; set; } = null!;

    public string AccountNumber { get; set; } = null!;

    public string RecieptNumber { get; set; } = null!;

    public bool IsVerified { get; set; }

    public string AdminComment { get; set; } = null!;

    public DateTime PaymentDate { get; set; }

    public string PayerName { get; set; } = null!;
}
