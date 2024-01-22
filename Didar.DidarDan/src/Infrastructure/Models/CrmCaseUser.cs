using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmCaseUser
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Guid UserId { get; set; }
}
