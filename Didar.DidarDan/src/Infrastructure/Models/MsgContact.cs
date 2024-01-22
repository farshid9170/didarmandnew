using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class MsgContact
{
    public Guid ContactId { get; set; }

    public Guid? OwnerId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Compnay { get; set; }

    public string? JobTitle { get; set; }

    public string? Bussiness { get; set; }

    public string? HomePhone { get; set; }

    public string? Mobile { get; set; }

    public string? BusFax { get; set; }

    public string? HomeFax { get; set; }

    public string? Pager { get; set; }

    public string? Ipphone { get; set; }

    public string? UserName { get; set; }

    public string? PrimaryEmail { get; set; }

    public string? HomeWeb { get; set; }

    public string? BussinessWeb { get; set; }

    public string? ImAddress { get; set; }

    public int? CategoryId { get; set; }

    public string? BussinessAddress { get; set; }

    public string? HomeAddress { get; set; }

    public string? HomeCity { get; set; }

    public string? HomeZip { get; set; }

    public string? HomeProvince { get; set; }

    public string? HomeCountry { get; set; }

    public string? OfficeCity { get; set; }

    public string? OfficeZip { get; set; }

    public string? OfficeProvince { get; set; }

    public string? OfficeCountry { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? Comment { get; set; }

    public string? SecondaryEmail { get; set; }
}
