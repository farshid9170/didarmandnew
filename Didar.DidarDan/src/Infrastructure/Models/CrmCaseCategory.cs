using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmCaseCategory
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public string Color { get; set; } = null!;

    public bool IsDeleted { get; set; }
}
