using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BrcLocalizedItem
{
    public Guid ItemId { get; set; }

    public short Language { get; set; }

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? OtherPhoneNumbers { get; set; }

    public string? BusinessTime { get; set; }

    public string? Fax { get; set; }

    public string? LocalizeGeneralField1 { get; set; }

    public string? LocalizeGeneralField2 { get; set; }

    public string? Code { get; set; }

    public virtual BrcItem Item { get; set; } = null!;
}
