using System;
using PSCalculator.Commands;
using PSCalculator.Components;
using System.Windows.Input;
using System.Numerics;
using System.Net.Http.Headers;

namespace PSCalculator.ViewModels
{
    partial class MainViewModel : ViewModelBase
    {
        /// <summary>
        /// properties for item dimensions and actual weight, with change notification.
        /// </summary>

        private double _itemDimention1;
        private double _itemDimention2;
        private double _itemDimention3;
        private double _actualWeight;

        private string _UPSTier = "Not Calculated";
        private string _packageSize = "Not Calculated";
        private string _pRTolerance = "Not Calculated";
        private string _packageCubicVolume = "Not Calculated";

        private PackageDetails _packageDetails = null!;
        private string _listOfTriggeredRules = String.Empty;


        /// <summary>
        /// Gets the command to calculate the data based on the item dimensions and actual weight.
        /// </summary>
        public ICommand SubmitCommand { get; }
        public ICommand ResetCommand { get; }


        /// <summary>
        /// Gets or sets the first dimension of the item (e.g., length).
        /// </summary>
        public double ItemDimention1
        {
            get { return _itemDimention1; }
            set
            {
                if (_itemDimention1 != value)
                {
                    _itemDimention1 = value;
                    OnPropertyChanged(nameof(ItemDimention1));
                    OnPropertyChanged(nameof(IsSubmitEnable));
                }
            }
        }

        /// <summary>
        /// Gets or sets the second dimension of the item (e.g., width).
        /// </summary>
        public double ItemDimention2
        {
            get { return _itemDimention2; }
            set
            {
                if (_itemDimention2 != value)
                {
                    _itemDimention2 = value;
                    OnPropertyChanged(nameof(ItemDimention2));
                    OnPropertyChanged(nameof(IsSubmitEnable));
                }
            }
        }

        /// <summary>
        /// Gets or sets the third dimension of the item (e.g., height).
        /// </summary>
        public double ItemDimention3
        {
            get { return _itemDimention3; }
            set
            {
                if (_itemDimention3 != value)
                {
                    _itemDimention3 = value;
                    OnPropertyChanged(nameof(IsSubmitEnable));
                    OnPropertyChanged(nameof(ItemDimention3));
                }
            }
        }


        /// <summary>
        /// Gets or sets the actual weight of the item.
        /// </summary>
        public double ActualWeight
        {
            get { return _actualWeight; }
            set
            {
                if (_actualWeight != value)
                {
                    _actualWeight = value;
                    OnPropertyChanged(nameof(ActualWeight));
                    OnPropertyChanged(nameof(IsSubmitEnable));
                }
            }
        }



        // Calculated package Properties for results display, with change notification.

        /// <summary>
        /// UPS Tier is a string that represents the calculated UPS shipping tier based on the item dimensions and weight. 
        /// It is updated when the calculation is performed.
        /// </summary>
        public string UPSTier
        {
            get { return _UPSTier; }
            set
            {
                if (_UPSTier != value)
                {
                    _UPSTier = value;
                    OnPropertyChanged(nameof(UPSTier));
                }
            }
        }

        /// <summary>
        /// Gets or sets the calculated package size as a string in the format "Length x Width x Height".
        /// </summary>
        public string PackageSize
        {
            get { return _packageSize; }
            set
            {
                if (_packageSize != value)
                {
                    _packageSize = value;
                    OnPropertyChanged(nameof(PackageSize));
                }
            }
        }

        /// <summary>
        /// Gets or sets the calculated per-side tolerance applied to the item dimensions, represented as a string.
        /// </summary>
        public string PRTolerance
        {
            get { return _pRTolerance; }
            set
            {
                if (_pRTolerance != value)
                {
                    _pRTolerance = value;
                    OnPropertyChanged(nameof(PRTolerance));
                }
            }
        }

        /// <summary>
        /// Gets or sets the calculated package cubic volume as a string, representing the total volume of the package in cubic inches.
        /// </summary>
        public string PackageCubicVolume
        {
            get { return _packageCubicVolume; }
            set
            {
                if (_packageCubicVolume != value)
                {
                    _packageCubicVolume = value;
                    OnPropertyChanged(nameof(PackageCubicVolume));
                }
            }
        }

        /// <summary>
        /// Gets or sets the PackageDetails component, which is used to display the calculated package details in the UI.
        /// </summary>
        public PackageDetails PackageDetails
        {
            get { return _packageDetails; }
            set
            {
                if (_packageDetails != value)
                {
                    _packageDetails = value;
                    OnPropertyChanged(nameof(PackageDetails));
                }
            }
        }


        /// <summary>
        /// Gets a value indicating whether the Submit button should be 
        /// enabled based on the validity of the input dimensions and weight.
        /// </summary>
        public bool IsSubmitEnable => 
            ItemDimention1 is > 0 && 
            ItemDimention2 is > 0 && 
            ItemDimention3 is > 0 && 
            ActualWeight > 0;


        /// <summary>
        /// Gets or sets the list of triggered rules as a string, 
        /// which represents the rules that were triggered during the package evaluation process.
        /// </summary>
        public string ListOfTriggeredRules 
        {
            get { return _listOfTriggeredRules; }
            set 
            {
                if (_listOfTriggeredRules != value)
                {
                    _listOfTriggeredRules = value;
                    OnPropertyChanged(nameof(ListOfTriggeredRules));
                }
            }
        }


        /// <summary>
        /// Initializes a new instance of the MainViewModel class and 
        /// sets up the SubmitCommand for calculating package size and UPS tier.
        /// </summary>
        public MainViewModel()
        {
            SubmitCommand = new CalculateCommand(this);
            ResetCommand = new CleanFormCommand(this);
        }
    }
}

