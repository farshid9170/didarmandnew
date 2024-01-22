using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PayMerchant
{
    public Guid Id { get; set; }

    public string UniqueName { get; set; } = null!;

    public string Website { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string EmergencyPhone { get; set; } = null!;

    public virtual ICollection<PayMerchantLocalize> PayMerchantLocalizes { get; set; } = new List<PayMerchantLocalize>();

    public virtual ICollection<PayPayment> PayPayments { get; set; } = new List<PayPayment>();
}
