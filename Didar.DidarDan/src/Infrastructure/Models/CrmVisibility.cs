using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmVisibility
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public bool? IsDefault { get; set; }

    public Guid ParentId { get; set; }

    public byte PersonDefaultType { get; set; }

    public byte CompanyDefaultType { get; set; }

    public byte DealDefaultType { get; set; }

    public byte CardDefaultType { get; set; }

    public byte ProductDefaultType { get; set; }
}
