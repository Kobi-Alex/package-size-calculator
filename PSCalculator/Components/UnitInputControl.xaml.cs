using System;
using System.Windows;
using System.Windows.Controls;

namespace PSCalculator.Components
{
    /// <summary>
    /// Interaction logic for UnitInputControl.xaml
    /// </summary>
    public partial class UnitInputControl : UserControl
    {

        public static readonly DependencyProperty UnitProperty =
            DependencyProperty.Register(nameof(Unit), typeof(string), typeof(UnitInputControl), new PropertyMetadata("px"));

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(double), typeof(UnitInputControl), new PropertyMetadata(0.0));

        public string Unit
        {
            get { return (string)GetValue(UnitProperty); }
            set { SetValue(UnitProperty, value); }
        }

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }


        public UnitInputControl()
        {
            InitializeComponent();
        }
    }
}
