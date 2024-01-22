using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmExportItem
{
    public Guid Id { get; set; }

    public Guid ExportId { get; set; }

    public int RowsCount { get; set; }

    public string? Query { get; set; }

    public short Status { get; set; }

    public short Retry { get; set; }

    public DateTime RegisterDate { get; set; }
}
