using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PaymentInstallmentSchedule
{
    public Guid Id { get; set; }

    public Guid PaymentInstallmentId { get; set; }

    /// <summary>
    /// Type of schedule: Send sms, add activity and so on
    /// </summary>
    public int Type { get; set; }

    public DateTime ScheduledDate { get; set; }

    public string? Data { get; set; }

    public int Status { get; set; }

    public virtual PaymentInstallment PaymentInstallment { get; set; } = null!;
}
