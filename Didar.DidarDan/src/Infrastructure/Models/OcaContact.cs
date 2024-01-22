using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class OcaContact
{
    public Guid Id { get; set; }

    public string? ContactNumber { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Ssn { get; set; }

    public string? EmergencyPhone { get; set; }

    public string? MobilePhone { get; set; }

    public string? Email { get; set; }

    public string? Fax { get; set; }

    public string? Address { get; set; }

    public Guid? SenderId { get; set; }

    public int? Classification { get; set; }

    public int? Priority { get; set; }

    public Guid GroupId { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public string? ContactAttachments { get; set; }

    public string? CommonData1 { get; set; }

    public string? CommonData2 { get; set; }

    public int ContactStatus { get; set; }

    public string? FinalResult { get; set; }

    public string? UserFeedback { get; set; }

    public int? UserFeedbackRate { get; set; }

    public DateTime? RegisterDateTime { get; set; }

    public DateTime? FinalResultRegisterDateTime { get; set; }

    public string? Organization { get; set; }

    public string? Department { get; set; }

    public string? Position { get; set; }

    public string? FinalResultAttachments { get; set; }

    public string? ExtraSingleLineText1 { get; set; }

    public string? ExtraSingleLineText2 { get; set; }

    public string? ExtraSingleLineText3 { get; set; }

    public string? ExtraSingleLineText4 { get; set; }

    public string? ExtraMultiLineText1 { get; set; }

    public string? ExtraMultiLineText2 { get; set; }

    public int? TraceBackCode { get; set; }

    public int? ContactResultStatus { get; set; }

    public Guid? ResponsibleUserId { get; set; }

    public int IdentityNumber { get; set; }

    public bool? ExtraCheckBox1 { get; set; }

    public bool? ExtraCheckBox2 { get; set; }

    public bool? ExtraCheckBox3 { get; set; }

    public bool? ExtraCheckBox4 { get; set; }

    public string? FatherName { get; set; }

    public string? BirthCertificateNumber { get; set; }

    public string? OfficePhone { get; set; }

    public string? HomePhone { get; set; }

    public string? PostalCode { get; set; }

    public DateTime? BirthDate { get; set; }

    public Guid? ProvinceId { get; set; }

    public Guid? CityId { get; set; }

    public string? CommonData3 { get; set; }

    public string? CommonData4 { get; set; }

    public bool? IsPublished { get; set; }

    public virtual ICollection<OcaContactsComment> OcaContactsComments { get; set; } = new List<OcaContactsComment>();
}
