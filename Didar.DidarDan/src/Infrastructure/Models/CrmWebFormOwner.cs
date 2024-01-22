using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmWebFormOwner
{
    public Guid Id { get; set; }

    public Guid WebFormId { get; set; }

    public Guid UserId { get; set; }

    public bool IsOwner { get; set; }
}
