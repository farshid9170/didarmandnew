using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmExport
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public Guid UserId { get; set; }

    public string Types { get; set; } = null!;

    public short Status { get; set; }

    public DateTime RegisterDate { get; set; }

    public DateTime CompletedDate { get; set; }

    public int RowsCount { get; set; }
}
