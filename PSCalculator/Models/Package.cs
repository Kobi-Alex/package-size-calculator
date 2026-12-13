using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSCalculator.Models
{
    /// <summary>
    /// Represents a package with dimensions (length, width, height) and provides a formatted string representation of the package size.
    /// </summary>
    internal class Package
    {
        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public string PackageSize => $"{Length}\" x {Width}\" x {Height}\"";

       
    }
}
