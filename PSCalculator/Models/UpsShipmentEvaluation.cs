using PSCalculator.Enums;
using System;
using System.Collections.Generic;

namespace PSCalculator.Models
{
    internal class UpsShipmentEvaluation
    {
        // Calculated Package Size (Sorted: Length >= Width >= Height)
        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string PackageSize => $"{Length} x {Width} x {Height}";


        // Custom Tolerance & Volume Metrics
        public double RawItemVolume { get; set; }
        public double AppliedSideTolerance { get; set; }
        public int BoxCubicInches { get; set; }
        public int Girth { get; set; }
        public int LengthPlusGirth { get; set; }


        // Weight Calculations (in lbs)
        public int RoundedActualWeight { get; set; }
        public int CalculatedGrossWeight  { get; set; }
        public int MinimumBillableWeight { get; set; }
        public int DimWeightDaily { get; set; }
        public int DimWeightRetail { get; set; }
        public int FinalBillableWeightDaily { get; set; }
        public int FinalBillableWeightRetail { get; set; }


        // UPS Classification & Compliance Flags
        public string? SurchargeTier { get; set; }
        public bool RequiresHeavyPackageLabel { get; set; } // > 70 lbs rule
        public List<string> TriggeredRules { get; set; } = new List<string>();

    }
}
