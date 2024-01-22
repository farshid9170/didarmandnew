using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmImportItem
{
    public Guid Id { get; set; }

    public Guid ImportId { get; set; }

    public int RowNumber { get; set; }

    public string? Query { get; set; }

    public short Status { get; set; }

    public int NewCount { get; set; }

    public int EditCount { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime RegisterDate { get; set; }
}
