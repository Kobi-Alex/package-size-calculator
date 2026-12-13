using System;
using System.ComponentModel;


namespace PSCalculator.ViewModels
{
    /// <summary>
    /// Implementation INotifyPropertyChanged interface
    /// </summary>
    partial class ViewModelBase : INotifyPropertyChanged, IDisposable
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string? propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual void Dispose() { }
    }
}
