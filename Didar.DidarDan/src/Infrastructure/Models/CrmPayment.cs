using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmPayment
{
    public Guid Id { get; set; }

    public Guid? BizDomainId { get; set; }

    public Guid? CreatorId { get; set; }

    public Guid? ContactId { get; set; }

    public Guid? DealId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public long? Amount { get; set; }

    public int? Status { get; set; }

    public DateTime? RegisterTime { get; set; }

    public DateTime? LastUpdateTime { get; set; }

    public int? TransactionType { get; set; }

    public string? TransactionId { get; set; }

    public int? ErrorCode { get; set; }

    public string? ErrorMessage { get; set; }

    public string? CardNumber { get; set; }

    public string? RefId { get; set; }

    public virtual ICollection<PaymentInstallment> PaymentInstallments { get; set; } = new List<PaymentInstallment>();
}
