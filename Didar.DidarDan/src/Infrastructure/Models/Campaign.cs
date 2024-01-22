using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Campaign
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string MobilePhone { get; set; } = null!;

    public string EmailAddress { get; set; } = null!;

    public bool HasDiscount { get; set; }

    public string DiscountCode { get; set; } = null!;

    public Guid SellerId { get; set; }

    public string CampaignCode { get; set; } = null!;

    public int LinkClick { get; set; }

    public int ClickToCall { get; set; }

    public DateTime CampaignDate { get; set; }

    public DateTime? LinkClickUpdateDate { get; set; }

    public DateTime? ClickToCallUpdateDate { get; set; }
}
