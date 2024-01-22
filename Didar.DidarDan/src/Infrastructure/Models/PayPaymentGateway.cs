using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PayPaymentGateway
{
    public Guid Id { get; set; }

    public string UniqueName { get; set; } = null!;

    public string ProviderAssembly { get; set; } = null!;

    public string ProviderType { get; set; } = null!;

    public virtual ICollection<PayPayment> PayPayments { get; set; } = new List<PayPayment>();
}
