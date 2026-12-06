using PSCalculator.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PSCalculator.Models
{
    internal class UpsShipmentEvaluation
    {
        // Calculated Package Size (Sorted: Length >= Width >= Height)
        public Package Package { get; set; }


        // Custom Tolerance & Volume Metrics
        public double RawItemVolume { get; set; }
        public double AppliedSideTolerance { get; set; }
        public int BoxCubicInches { get; set; }
        public int Girth { get; set; }
        public int LengthPlusGirth { get; set; }


        // Weight Calculations (in lbs)
        public int RoundedActualWeight { get; set; }
        public int MinimumBillableWeight { get; set; }


        // UPS Classification & Compliance Flags
        public UpsSurchargeTier SurchargeTier { get; set; }
        public bool RequiresHeavyPackageLabel { get; set; } // > 70 lbs rule
        public List<string> TriggeredRules { get; set; } = new List<string>();

    }
}
