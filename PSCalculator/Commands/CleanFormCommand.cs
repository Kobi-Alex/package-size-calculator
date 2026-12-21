using System;
using PSCalculator.ViewModels;

namespace PSCalculator.Commands
{
    internal class CleanFormCommand : CommandBase
    {
        private readonly MainViewModel _viewModel;

        public CleanFormCommand(MainViewModel mainViewModel)
        {
            _viewModel = mainViewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.ItemDimention1 = 0;
            _viewModel.ItemDimention2 = 0;
            _viewModel.ItemDimention3 = 0;
            _viewModel.ActualWeight = 0;

            _viewModel.PackageWeight = "Not Calculated";
            _viewModel.UPSTier = "Not Calculated";
            _viewModel.PackageSize = "Not Calculated";
            _viewModel.PRTolerance = "Not Calculated";
            _viewModel.PackageCubicVolume = "Not Calculated";
        }
    }
}
