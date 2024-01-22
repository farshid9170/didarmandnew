using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UimuserMenu
{
    public int SiteId { get; set; }

    public string Name { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<UimuserMenuItem> UimuserMenuItems { get; set; } = new List<UimuserMenuItem>();
}
