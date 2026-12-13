using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSCalculator.Enums
{
    public enum MeasuresOfUnits
    {
        [Description("in")] Inches,
        [Description("cm")] Centimeterts,
        [Description("m")]  Meters,
        [Description("ft")] Feet,
        [Description("yd")] Yards,
        [Description("oz")] Ounces,
        [Description("lb")] Pounds,
    }
}
