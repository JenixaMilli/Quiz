using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Labb3_NET22.Infrastructure
{
    // Stöd för både sync och async kommandon + RaiseCanExecuteChanged
    public sealed class RelayCommand : ICommand
    {
        private readonly Func<object?, Task>? _execAsync;
        private readonly Action<object?>? _exec;
        private readonly Predicate<object?>? _can;

        public RelayCommand(Action<object?> exec, Predicate<object?>? can = null)
        {
            _exec = exec;
            _can = can;
        }

        public RelayCommand(Func<object?, Task> execAsync, Predicate<object?>? can = null)
        {
            _execAsync = execAsync;
            _can = can;
        }

        public bool CanExecute(object? parameter) => _can?.Invoke(parameter) ?? true;

        public async void Execute(object? parameter)
        {
            try
            {
                if (_execAsync != null) await _execAsync(parameter).ConfigureAwait(false);
                else _exec?.Invoke(parameter);
            }
            catch (Exception ex)
            {
                // Svälj inte tyst—visa enkelt fel i debug, i produktion kan man logga
                System.Diagnostics.Debug.WriteLine(ex);
                System.Windows.MessageBox.Show(ex.Message, "Fel", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public event EventHandler? CanExecuteChanged;
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}