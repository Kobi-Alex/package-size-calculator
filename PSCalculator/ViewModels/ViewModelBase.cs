using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace PSCalculator.ViewModels
{
    /// <summary>
    /// Implementation INotifyPropertyChanged interface
    /// </summary>
    partial class ViewModelBase : INotifyPropertyChanged, IDisposable
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? p = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
        }

        public virtual void Dispose() { }
    }
}
