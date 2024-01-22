using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccBizDomain
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Subtitle { get; set; } = null!;

    public string Logo { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid OwnerId { get; set; }

    public Guid CreatorId { get; set; }

    public DateTime RegisterTime { get; set; }

    public int CurrentCredit { get; set; }

    public string TranslationXml { get; set; } = null!;

    public int ContactPointId { get; set; }

    public Guid AffiliateId { get; set; }

    public Guid ApiKey { get; set; }

    public string ReferrerSite { get; set; } = null!;

    public string ReferrerUrl { get; set; } = null!;

    public string Source { get; set; } = null!;

    public string Medium { get; set; } = null!;

    public string Campaign { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string SetupStatus { get; set; } = null!;

    public string Settings { get; set; } = null!;

    public Guid ProvinceId { get; set; }

    public bool IsRecommended { get; set; }

    public int IsDirectVisitor { get; set; }

    public bool IsDisabled { get; set; }

    public bool IsUsedFreeExtended { get; set; }

    public Guid ReferralUserId { get; set; }

    public short ReferralStatus { get; set; }

    public string Channel { get; set; } = null!;

    public string Cta { get; set; } = null!;

    public Guid ArmitisOwnerId { get; set; }

    public string ArmitisComments { get; set; } = null!;

    public int MaxUserCount { get; set; }

    public DateTime ExpirationDate { get; set; }

    public int PaidPrice { get; set; }

    public int MaxUpload { get; set; }

    public int LastRenewalDays { get; set; }

    public Guid ArmitisTrainerId { get; set; }

    public DateTime LastAccessTime { get; set; }

    public string? BlockMessage { get; set; }

    public string InvoiceInfo { get; set; } = null!;

    public bool InvoiceInfoCanEdit { get; set; }

    public string Term { get; set; } = null!;

    public short CustomerType { get; set; }

    public string? LandUrl { get; set; }

    public string? DeviceTypeName { get; set; }

    public long UsageStorage { get; set; }

    public int? PackageCode { get; set; }

    public Guid ArmitisOwnerCsid { get; set; }

    public Guid? ArmitisExtenderId { get; set; }

    public int Csstatus { get; set; }

    public byte[] Rv { get; set; } = null!;

    public virtual ICollection<AccBilling> AccBillings { get; set; } = new List<AccBilling>();

    public virtual ICollection<AccBoughtCreditPackage> AccBoughtCreditPackages { get; set; } = new List<AccBoughtCreditPackage>();

    public virtual ICollection<AccLastUserSelection> AccLastUserSelections { get; set; } = new List<AccLastUserSelection>();

    public virtual ICollection<AccUserBizDomain> AccUserBizDomains { get; set; } = new List<AccUserBizDomain>();

    public virtual ICollection<AccWorkGroup> AccWorkGroups { get; set; } = new List<AccWorkGroup>();

    public virtual ICollection<BizDomainEventLog> BizDomainEventLogs { get; set; } = new List<BizDomainEventLog>();

    public virtual ICollection<CntImportJob> CntImportJobs { get; set; } = new List<CntImportJob>();

    public virtual ICollection<CntSource> CntSources { get; set; } = new List<CntSource>();

    public virtual ICollection<CrmCurrencyLog> CrmCurrencyLogs { get; set; } = new List<CrmCurrencyLog>();

    public virtual ICollection<CrmInvoiceImportJob> CrmInvoiceImportJobs { get; set; } = new List<CrmInvoiceImportJob>();

    public virtual ICollection<CrmManagerQuote> CrmManagerQuotes { get; set; } = new List<CrmManagerQuote>();

    public virtual ICollection<CrmProductImportJob> CrmProductImportJobs { get; set; } = new List<CrmProductImportJob>();

    public virtual ICollection<CrmWiki> CrmWikis { get; set; } = new List<CrmWiki>();

    public virtual ICollection<CtfCustomField> CtfCustomFields { get; set; } = new List<CtfCustomField>();

    public virtual ICollection<LblLabel> LblLabels { get; set; } = new List<LblLabel>();

    public virtual ICollection<SmsNumber> SmsNumbers { get; set; } = new List<SmsNumber>();

    public virtual ICollection<SmsQuote> SmsQuotes { get; set; } = new List<SmsQuote>();

    public virtual ICollection<SmsRule> SmsRules { get; set; } = new List<SmsRule>();

    public virtual ICollection<Target> Targets { get; set; } = new List<Target>();

    public virtual ICollection<TicketingLog> TicketingLogs { get; set; } = new List<TicketingLog>();
}
