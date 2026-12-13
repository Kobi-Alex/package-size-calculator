using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace PSCalculator.Enums
{
    public enum UpsSurchargeTier
    {
        [Description("Standard")] Standard,
        [Description("Additional handling")]AdditionalHandling,
        [Description("Large package")]LargePackage,
        [Description("Oversize limit ! Freight required")] OverMaximumLimits_FreightRequired
    }
}
