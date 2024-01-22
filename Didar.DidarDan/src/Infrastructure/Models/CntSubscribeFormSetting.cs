using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntSubscribeFormSetting
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string Setting { get; set; } = null!;

    public Guid OwnerId { get; set; }
}
