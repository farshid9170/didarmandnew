using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmDeal
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid CategoryId { get; set; }

    public Guid OwnerId { get; set; }

    public Guid ContactId { get; set; }

    public string OtherContactIds { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public byte Status { get; set; }

    public byte Probability { get; set; }

    public decimal Price { get; set; }

    public decimal? Adjustment { get; set; }

    public DateTime RegisterTime { get; set; }

    public bool IsFirstWon { get; set; }

    public DateTime ChangeToWonTime { get; set; }

    public DateTime ChangeToLossTime { get; set; }

    public byte VerifiedStatus { get; set; }

    public Guid ConfirmingUserId { get; set; }

    public string UnverifiedReason { get; set; } = null!;

    public DateTime LastTrackingTime { get; set; }

    public bool HasTracking { get; set; }

    public DateTime HandleInFuture { get; set; }

    public decimal EstimatedPrice { get; set; }

    public Guid SourceId { get; set; }

    public Guid ReferrerId { get; set; }

    public DateTime NextTrackingTime { get; set; }

    public Guid PipelineStageId { get; set; }

    public Guid PipelineId { get; set; }

    public DateTime EffectiveTime { get; set; }

    public Guid KeepInTouchBizdomainId { get; set; }

    public DateTime KeepInTouchSetDate { get; set; }

    public short Pin { get; set; }

    public Guid LostReasonId { get; set; }

    public string LostReasonNote { get; set; } = null!;

    public DateTime LastUpdateTime { get; set; }

    public DateTime? ExpectedCloseDate { get; set; }

    public byte VisibilityType { get; set; }

    public short Feedback { get; set; }

    public DateTime? NextActivityDate { get; set; }

    public DateTime? LastActivityUpdateTime { get; set; }

    public int Code { get; set; }

    public Guid LabelId { get; set; }

    public string LostReasonOther { get; set; } = null!;

    public string SourceOther { get; set; } = null!;

    public string Fields { get; set; } = null!;

    public byte[] Rv { get; set; } = null!;

    public Guid LosingUserId { get; set; }

    public bool IsPaid { get; set; }

    public string? PaymentShortLink { get; set; }

    public Guid PersonId { get; set; }

    public Guid CompanyId { get; set; }

    public DateTime EnterPipelineDate { get; set; }

    public Guid? CreatorId { get; set; }

    public long? CurrencyId { get; set; }

    public short Origination { get; set; }

    public int SourceTypeId { get; set; }

    public long DidarId { get; set; }

    public virtual ICollection<CrmDealProduct> CrmDealProducts { get; set; } = new List<CrmDealProduct>();

    public virtual ICollection<CrmInvoice> CrmInvoices { get; set; } = new List<CrmInvoice>();

    public virtual CrmCurrency? Currency { get; set; }

    public virtual ICollection<Deal> Deals { get; set; } = new List<Deal>();

    public virtual ICollection<PaymentInstallment> PaymentInstallments { get; set; } = new List<PaymentInstallment>();

    public virtual CrmSourceType SourceType { get; set; } = null!;
}
