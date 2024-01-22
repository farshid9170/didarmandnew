using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LctCatalog
{
    public Guid Id { get; set; }

    public string PagesXml { get; set; } = null!;

    public string Pdffile { get; set; } = null!;

    public string Theme { get; set; } = null!;

    public bool HardCover { get; set; }

    public bool HardSections { get; set; }

    public string Company { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Fax { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Website { get; set; } = null!;

    public bool IsRightToLeft { get; set; }

    public int OffLineOrder { get; set; }
}
