using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Uimsite
{
    public string Domain { get; set; } = null!;

    public Guid Id { get; set; }

    public bool IsReadOnly { get; set; }

    public string BizDomainName { get; set; } = null!;

    public string TranslationXml { get; set; } = null!;

    public virtual ICollection<Uimdomain> Uimdomains { get; set; } = new List<Uimdomain>();
}
