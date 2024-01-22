using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SvcUserBoughtService
{
    public Guid Id { get; set; }

    public Guid? ServiceId { get; set; }

    public Guid? PackageId { get; set; }

    public Guid UserId { get; set; }

    public int Price { get; set; }

    public DateTime RegisterDate { get; set; }

    public bool IsUsed { get; set; }

    public Guid PaymentId { get; set; }

    public bool PaymentVerified { get; set; }

    public virtual SvcService? Service { get; set; }
}
