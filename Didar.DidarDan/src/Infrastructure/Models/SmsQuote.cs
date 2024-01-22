using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsQuote
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Category { get; set; } = null!;

    public string Text { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string EmailText { get; set; } = null!;

    public string EmailSubject { get; set; } = null!;

    public virtual AccBizDomain BizDomain { get; set; } = null!;
}
