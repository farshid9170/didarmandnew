using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BnkLoan
{
    public Guid Id { get; set; }

    public bool IsActive { get; set; }

    public int MinAmount { get; set; }

    public int MaxAmount { get; set; }

    public short MinTermInMonths { get; set; }

    public short MaxTermInMonths { get; set; }

    public byte FormulaType { get; set; }

    public double MinRate { get; set; }

    public short MaxMonthsBetweenIssues { get; set; }

    public double? MaxRate { get; set; }
}
