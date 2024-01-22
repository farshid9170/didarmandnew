using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PaymentInstallment
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public decimal Amount { get; set; }

    public Guid DealId { get; set; }

    public int Status { get; set; }

    public string? PaymentNote { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public DateTime? PayedDate { get; set; }

    public DateTime DueDate { get; set; }

    /// <summary>
    /// Bank paymentID , crmPayment.Id
    /// </summary>
    public Guid? PaymentId { get; set; }

    public bool IsDeleted { get; set; }

    public Guid CreatorId { get; set; }

    public Guid? PayerId { get; set; }

    public Guid? EditorId { get; set; }

    public Guid BizdomainId { get; set; }

    public long? CurrencyId { get; set; }

    public virtual CrmDeal Deal { get; set; } = null!;

    public virtual CrmPayment? Payment { get; set; }

    public virtual ICollection<PaymentInstallmentSchedule> PaymentInstallmentSchedules { get; set; } = new List<PaymentInstallmentSchedule>();
}
