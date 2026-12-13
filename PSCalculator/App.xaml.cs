using PSCalculator.ViewModels;
using System;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Navigation;

namespace PSCalculator
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var window = new MainWindow { DataContext = new MainViewModel() };
            window.Show();

            DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show(args.Exception.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true; // ← app continues instead of crashing
            };
        }
    }

}
