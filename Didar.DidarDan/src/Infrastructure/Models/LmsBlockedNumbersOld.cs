using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LmsBlockedNumbersOld
{
    public string Number { get; set; } = null!;

    public DateTime RegisterDate { get; set; }
}
