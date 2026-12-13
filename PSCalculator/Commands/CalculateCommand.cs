using System;
using PSCalculator.Components;
using PSCalculator.Enums;
using PSCalculator.Helpers;
using PSCalculator.Models;
using PSCalculator.ViewModels;

namespace PSCalculator.Commands
{
    internal class CalculateCommand : CommandBase
    {
        private readonly MainViewModel _viewModel;
        private readonly PackageSizeRulesHelper _packageSizeRulesHelper;
        private readonly PackageDetails _packageDetails;

        public CalculateCommand(MainViewModel mainViewModel)
        {
            _viewModel = mainViewModel;
            _packageSizeRulesHelper = new PackageSizeRulesHelper();
            _packageDetails = new PackageDetails();
        }

        public override void Execute(object? parameter)
        {
            if (_viewModel.PackageDetails == null)
            {
                _viewModel.PackageDetails = _packageDetails;
            }

            var result = _packageSizeRulesHelper.CalculatePackageAndRules(
                         _viewModel.ItemDimention1,
                         _viewModel.ItemDimention2,
                         _viewModel.ItemDimention3,
                         _viewModel.ActualWeight);


            UpdateViewModelProperties(result);

        }

        private void UpdateViewModelProperties(UpsShipmentEvaluation result)
        {
            _viewModel.UPSTier = EnumExtentions.GetDescription(result.SurchargeTier).ToString();
            _viewModel.PackageSize = result.PackageSize.ToString();
            _viewModel.PRTolerance = result.AppliedSideTolerance.ToString();
            _viewModel.PackageCubicVolume = result.RawItemVolume.ToString();

            ChangeUnitOfMeasures(MeasuresOfUnits.Inches); // Example: Change to inches, you can modify this based on user selection
        }

        private void ChangeUnitOfMeasures(MeasuresOfUnits unit)
        {
            // Implement logic to change the unit of measure for the dimensions and weight
            // This could involve converting the values in the ViewModel based on the selected unit
            
            var unitString = EnumExtentions.GetDescription(unit);

            _viewModel.PackageSize = _viewModel.PackageSize + $" {unitString}";
            _viewModel.PRTolerance = _viewModel.PRTolerance + $" {unitString}";
            _viewModel.PackageCubicVolume = _viewModel.PackageCubicVolume + $" cu {unitString}";



        }
    }
}
