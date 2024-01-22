using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UimuserMenuItem
{
    public string Title { get; set; } = null!;

    public bool IsLinked { get; set; }

    public int UserMenuId { get; set; }

    public string Section { get; set; } = null!;

    public string ParentItem { get; set; } = null!;

    public int Id { get; set; }

    public virtual UimuserMenu UserMenu { get; set; } = null!;
}
