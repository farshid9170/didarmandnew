using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmFullContact
{
    public Guid Id { get; set; }

    public string Key { get; set; } = null!;

    public short Type { get; set; }

    public string Data { get; set; } = null!;

    public short ResultStatus { get; set; }

    public DateTime ResultTime { get; set; }
}
