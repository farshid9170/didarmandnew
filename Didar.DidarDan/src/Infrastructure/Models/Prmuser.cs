using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Prmuser
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Ssn { get; set; } = null!;

    public short Gender { get; set; }

    public DateTime BirthDate { get; set; }

    public string PostalCode { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string HomePhone { get; set; } = null!;

    public string OfficePhone { get; set; } = null!;

    public string MobilePhone { get; set; } = null!;

    public string EmergencyPhone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Website { get; set; } = null!;

    public Guid CommonUserId { get; set; }

    public bool EmailConfirm { get; set; }

    public Guid ConfirmationCode { get; set; }

    public DateTime RegisterDate { get; set; }

    public short Active { get; set; }

    public Guid CountryId { get; set; }

    public Guid ProvinceId { get; set; }

    public Guid CityId { get; set; }

    public Guid JobId { get; set; }

    public string PictureFileName { get; set; } = null!;

    public int VerifiedSentEmailCount { get; set; }

    public DateTime VerifiedSentEmailDate { get; set; }

    public long Code { get; set; }

    public virtual ICollection<AccSecurityRequest> AccSecurityRequests { get; set; } = new List<AccSecurityRequest>();

    public virtual ICollection<BizDomainEventLog> BizDomainEventLogs { get; set; } = new List<BizDomainEventLog>();

    public virtual ICollection<CrmCurrencyLog> CrmCurrencyLogs { get; set; } = new List<CrmCurrencyLog>();

    public virtual ICollection<PrmpropertyValue> PrmpropertyValues { get; set; } = new List<PrmpropertyValue>();

    public virtual ICollection<Target> Targets { get; set; } = new List<Target>();

    public virtual ICollection<TicketingLog> TicketingLogs { get; set; } = new List<TicketingLog>();
}
