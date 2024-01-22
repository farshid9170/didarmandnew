using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CnmEmailCollector
{
    public Guid Id { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Province { get; set; } = null!;

    public string GeneralField1 { get; set; } = null!;

    public string GeneralField2 { get; set; } = null!;

    public bool? IsVerified { get; set; }

    public string UtmMedium { get; set; } = null!;
}
