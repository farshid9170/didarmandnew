using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PgwSamanMerchantDatum
{
    public Guid Id { get; set; }

    public string MerchantId { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string TableBorderColor { get; set; } = null!;

    public string TableBgcolor { get; set; } = null!;

    public string PageBgcolor { get; set; } = null!;

    public string PageBorderColor { get; set; } = null!;

    public string TitleFont { get; set; } = null!;

    public string TitleColor { get; set; } = null!;

    public string TitleSize { get; set; } = null!;

    public string TextFont { get; set; } = null!;

    public string TextColor { get; set; } = null!;

    public string TextSize { get; set; } = null!;

    public string TypeTextColor { get; set; } = null!;

    public string TypeTextSize { get; set; } = null!;

    public bool IsEnabled { get; set; }
}
