using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BnkInterest
{
    public Guid Id { get; set; }

    public bool IsActive { get; set; }

    public double OneMonthRate { get; set; }

    public double ThreeMonthsRate { get; set; }

    public double SixMonthsRate { get; set; }

    public double NineMonthsRate { get; set; }

    public double OneYearRate { get; set; }

    public double TwoYearsRate { get; set; }

    public double ThreeYearsRate { get; set; }

    public double FourYearsRate { get; set; }

    public double FiveYearsRate { get; set; }

    public double TenYearsRate { get; set; }

    public double GeneralRate1 { get; set; }

    public double GeneralRate2 { get; set; }

    public double GeneralRate3 { get; set; }

    public double GeneralRate4 { get; set; }

    public double GeneralRate5 { get; set; }

    public double GeneralRate6 { get; set; }

    public double GeneralRate7 { get; set; }

    public double GeneralRate8 { get; set; }

    public double GeneralRate9 { get; set; }

    public double GeneralRate10 { get; set; }
}
