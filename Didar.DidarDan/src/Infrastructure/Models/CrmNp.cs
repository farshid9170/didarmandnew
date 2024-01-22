using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmNp
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public byte Point { get; set; }

    public DateTime RegisterTime { get; set; }

    public string Options { get; set; } = null!;
}
