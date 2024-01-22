using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntContact
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public int Code { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public string PictureUrl { get; set; } = null!;

    public short Type { get; set; }

    public string MobilePhone { get; set; } = null!;

    public string Fax { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Websites { get; set; } = null!;

    public string OtherPhones { get; set; } = null!;

    public string Addresses { get; set; } = null!;

    public string OtherEmails { get; set; } = null!;

    public string BackgroundInfo { get; set; } = null!;

    public Guid CreatorId { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public string Position { get; set; } = null!;

    public Guid SourceId { get; set; }

    public string WorkPhone { get; set; } = null!;

    public string WorkPhoneExtension { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public string BankAccounts { get; set; } = null!;

    public string GlanceInfo { get; set; } = null!;

    public bool IsBlocked { get; set; }

    public Guid ReferrerId { get; set; }

    public int SourceCategory { get; set; }

    public Guid CountryId { get; set; }

    public Guid ProvinceId { get; set; }

    public Guid CityId { get; set; }

    public double GoogleLatitude { get; set; }

    public double GoogleLongitude { get; set; }

    public string EconomicIssue { get; set; } = null!;

    public string NationalCode { get; set; } = null!;

    public string ZipCode { get; set; } = null!;

    public Guid OwnerId { get; set; }

    public string ExternalSearchData { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public bool BirthDateisValid { get; set; }

    public Guid BirthDateMessageId { get; set; }

    public bool IsVip { get; set; }

    public byte LeadGenerationType { get; set; }

    public string CustomerCode { get; set; } = null!;

    public string NationalId { get; set; } = null!;

    public string RegistrationNumber { get; set; } = null!;

    public short LeadScore { get; set; }

    public short LeadStatus { get; set; }

    public bool IsCustomer { get; set; }

    public bool IsProspect { get; set; }

    public DateTime LastTrackingTime { get; set; }

    public DateTime HandleInFuture { get; set; }

    public string? MobilePhoneSearch { get; set; }

    public string? CodeSearch { get; set; }

    public string LastNoteInfo { get; set; } = null!;

    public DateTime LeadActivationTime { get; set; }

    public int IsLead { get; set; }

    public short DeleteReason { get; set; }

    public bool IsFailed { get; set; }

    public int ReportStatus { get; set; }

    public int? TrackingNoteCount { get; set; }

    public byte VisibilityType { get; set; }

    public short Feedback { get; set; }

    public string? FormattedMobilePhone { get; set; }

    public string Fields { get; set; } = null!;

    public byte[] Rv { get; set; } = null!;

    public long DidarId { get; set; }

    public short Origination { get; set; }

    public int SourceTypeId { get; set; }

    public virtual ICollection<CntContactStatus> CntContactStatuses { get; set; } = new List<CntContactStatus>();

    public virtual ICollection<CrmContactPoll> CrmContactPolls { get; set; } = new List<CrmContactPoll>();

    public virtual CrmSourceType SourceType { get; set; } = null!;

    public virtual ICollection<CrmSegment> Segments { get; set; } = new List<CrmSegment>();
}
