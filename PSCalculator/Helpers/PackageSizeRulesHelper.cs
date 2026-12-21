using System;
using System.Windows;
using PSCalculator.Enums;
using PSCalculator.Models;

namespace PSCalculator.Helpers
{
    /// <summary>
    /// Provides helper methods for calculating package sizes 
    /// and evaluating shipping rules based on item dimensions and weight.
    /// </summary>
    /// 
    internal class PackageSizeRulesHelper
    {
        public UpsShipmentEvaluation CalculatePackageAndRules(
            double itemDimention1, 
            double itemDimention2,
            double itemDimention3, 
            double actualWeight)
        {

            try
            {

                if (itemDimention1 <= 0 || itemDimention2 <= 0 || itemDimention3 <= 0 || actualWeight <= 0)
                {
                    throw new ArgumentException("Item dimensions and weight must be greater than zero.");
                }

                var result = new UpsShipmentEvaluation();

                const double epsilon = 1e-9;

                // 1. Calculate the raw item volume
                double rawVolume = itemDimention1 * itemDimention2 * itemDimention3;

                result.RawItemVolume = rawVolume;

                // 2. Apply my volume-based per-side tolerance rules
                //   - Volume <  1,728 in³     -> 0.5" per side
                //   - Volume <  10,368 in³    -> 1.0" per side
                //   - Volume <  17,280 in³    -> 1.5" per side
                //   - Volume >= 17,280 in³    -> 2.0" per side

                double sideTolerance = 0.0;
                int weightTolerance = 0;

                if (rawVolume < 1728.0)
                {
                    sideTolerance = 0.5;
                    weightTolerance = 1;
                }
                else if (rawVolume < 10368.0)
                {
                    sideTolerance = 1.0;
                    weightTolerance = 2;
                }
                else if (rawVolume < 17280.0)
                {
                    sideTolerance = 1.5;
                    weightTolerance = 4;
                }
                else
                {
                    sideTolerance = 2.0;
                    weightTolerance = 7;
                }

                result.AppliedSideTolerance = sideTolerance;
                result.CalculatedGrossWeight = (int)Math.Ceiling(actualWeight + weightTolerance - epsilon);


                // 3. Add tolerance to BOTH sides (2 * tolerance) then round UP to whole inches per UPS
                double totalDimensionAddition = 2.0 * sideTolerance;

                int boxDim1 = (int)Math.Ceiling((itemDimention1 + totalDimensionAddition) - epsilon);
                int boxDim2 = (int)Math.Ceiling((itemDimention2 + totalDimensionAddition) - epsilon);
                int boxDim3 = (int)Math.Ceiling((itemDimention3 + totalDimensionAddition) - epsilon);


                // 4. Sort dimensions to ensure Length >= Width >= Height
                int[] sortedDims = new[] { boxDim1, boxDim2, boxDim3 }.OrderByDescending(x => x).ToArray();

                result.Length = sortedDims[0];
                result.Width = sortedDims[1];
                result.Height = sortedDims[2];


                // 5. Calculate UPS geometric metrics on the final outer package size
                result.BoxCubicInches = result.Length * result.Width * result.Height;
                result.Girth = (2 * result.Width) + (2 * result.Height);
                result.LengthPlusGirth = result.Length + result.Girth;


                // 6. Round actual weight UP to next whole pound & compute DIM weights
                result.RoundedActualWeight = (int)Math.Ceiling(actualWeight - epsilon);
                result.DimWeightDaily = (int)Math.Ceiling((result.BoxCubicInches / 139.0) - epsilon);
                result.DimWeightRetail = (int)Math.Ceiling((result.BoxCubicInches / 166.0) - epsilon);


                // 7. Heavy Package safety rule (> 70 lbs)
                if (result.RoundedActualWeight > 70 && result.RoundedActualWeight <= 150)
                {
                    result.RequiresHeavyPackageLabel = true;
                    result.TriggeredRules.Add("Actual weight > 70 lbs: Attach UPS Heavy Package sticker.");
                }

                // 8. Evaluate all UPS Package Type & Surcharge Rules
                bool isOverMax = false;
                bool isLargePackage = false;
                bool isAdditionalHandling = false;
                bool triggersDimMinWeight = false;


                // --- A. Over Maximum Limits (OML) ---
                if (result.Length > 108)
                {
                    isOverMax = true;
                    result.TriggeredRules.Add($"Over Max Limits: Longest side ({result.Length}\") exceeds 108\".");
                }
                if (result.LengthPlusGirth > 165)
                {
                    isOverMax = true;
                    result.TriggeredRules.Add($"Over Max Limits: Length + Girth ({result.LengthPlusGirth}\") exceeds 165\".");
                }
                if (result.RoundedActualWeight > 150)
                {
                    isOverMax = true;
                    result.TriggeredRules.Add($"Over Max Limits: Weight ({result.RoundedActualWeight} lbs) exceeds 150 lbs.");
                }

                // --- B. Large Package Surcharge (LPS) ---
                if (!isOverMax)
                {
                    if (result.Length > 96)
                    {
                        isLargePackage = true;
                        result.TriggeredRules.Add($"Large Package: Longest side ({result.Length}\") exceeds 96\".");
                    }
                    if (result.LengthPlusGirth > 130)
                    {
                        isLargePackage = true;
                        result.TriggeredRules.Add($"Large Package: Length + Girth ({result.LengthPlusGirth}\") exceeds 130\".");
                    }
                    if (result.BoxCubicInches > 17280)
                    {
                        isLargePackage = true;
                        result.TriggeredRules.Add($"Large Package: Cubic volume ({result.BoxCubicInches} in³) exceeds 17,280 in³.");
                    }
                    if (result.RoundedActualWeight > 110)
                    {
                        isLargePackage = true;
                        result.TriggeredRules.Add($"Large Package: Actual weight ({result.RoundedActualWeight} lbs) exceeds 110 lbs.");
                    }
                }

                // --- C. Additional Handling Surcharge (AHS) ---
                if (!isOverMax && !isLargePackage)
                {
                    if (result.Length > 48)
                    {
                        isAdditionalHandling = true;
                        triggersDimMinWeight = true;
                        result.TriggeredRules.Add($"Additional Handling: Longest side ({result.Length}\") exceeds 48\".");
                    }
                    if (result.Width > 30)
                    {
                        isAdditionalHandling = true;
                        triggersDimMinWeight = true;
                        result.TriggeredRules.Add($"Additional Handling: Second-longest side ({result.Width}\") exceeds 30\".");
                    }
                    if (result.LengthPlusGirth > 105)
                    {
                        isAdditionalHandling = true;
                        triggersDimMinWeight = true;
                        result.TriggeredRules.Add($"Additional Handling: Length + Girth ({result.LengthPlusGirth}\") exceeds 105\".");
                    }
                    if (result.BoxCubicInches > 10368)
                    {
                        isAdditionalHandling = true;
                        triggersDimMinWeight = true;
                        result.TriggeredRules.Add($"Additional Handling: Cubic volume ({result.BoxCubicInches} in³) exceeds 10,368 in³.");
                    }
                    if (result.RoundedActualWeight > 50)
                    {
                        isAdditionalHandling = true;
                        result.TriggeredRules.Add($"Additional Handling: Actual weight ({result.RoundedActualWeight} lbs) exceeds 50 lbs.");
                    }
                }

                // 9. Assign Final Surcharge Tier & Enforce Minimum Billable Weights
                if (isOverMax)
                {
                    result.SurchargeTier = "Oversize limit!";
                    result.MinimumBillableWeight = result.RoundedActualWeight;
                }
                else if (isLargePackage)
                {
                    result.SurchargeTier = "Large package";
                    result.MinimumBillableWeight = 90; // UPS enforces 90 lb minimum on Large Packages
                }
                else if (isAdditionalHandling)
                {
                    result.SurchargeTier = "Additional handling";
                    // UPS enforces 40 lb minimum when AHS is triggered by dimensions/volume
                    result.MinimumBillableWeight = triggersDimMinWeight ? 40 : 0;
                }
                else
                {
                    result.SurchargeTier = "Standard";
                    result.MinimumBillableWeight = 0;
                }

                // 10. Calculate Final Billable Weight = Max(Actual, DIM, Tier Minimum)
                result.FinalBillableWeightDaily = Math.Max(result.RoundedActualWeight, Math.Max(result.DimWeightDaily, result.MinimumBillableWeight));
                result.FinalBillableWeightRetail = Math.Max(result.RoundedActualWeight, Math.Max(result.DimWeightRetail, result.MinimumBillableWeight));
           

                return result;

            }
            catch (ArgumentException ex)
            {
                // Handle invalid input values
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                throw;
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }
    }
}
