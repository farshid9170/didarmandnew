using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntImportJobDatum
{
    public Guid Id { get; set; }

    public Guid ImportJobId { get; set; }

    public DateTime ImportTime { get; set; }

    public string Data { get; set; } = null!;

    public virtual CntImportJob ImportJob { get; set; } = null!;
}
