using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Labb3_NET22.Core;
using Microsoft.Win32;

namespace Labb3_NET22.ViewModels
{
    public sealed class EditViewModel : Infrastructure.ViewModelBase
    {
        private readonly IQuizStore _store;
        private string _quizName = "";
        public string QuizName
        {
            get => _quizName; 
            set { Set(ref _quizName, value); _saveCommand?.RaiseCanExecuteChanged(); }
        }

        public ObservableCollection<QuestionBundle> Questions { get; } = new();
        public int SelectedIndex { get; set; } = -1;

        private Infrastructure.RelayCommand? _openCommand;
        private Infrastructure.RelayCommand? _saveCommand;
        private Infrastructure.RelayCommand? _addCommand;
        private Infrastructure.RelayCommand? _removeCommand;

        private QuizBundle _working = new();

        public ICommand OpenCommand => _openCommand ??= new Infrastructure.RelayCommand(async _ => await OpenAsync());
        public ICommand SaveCommand => _saveCommand ??= new Infrastructure.RelayCommand(
            execAsync: async _ => await SaveAsync(),
            can: _ => Questions.Count > 0 && !string.IsNullOrWhiteSpace(QuizName)
        );
        public ICommand AddCommand => _addCommand ??= new Infrastructure.RelayCommand(_ =>
        {
            Questions.Add(new QuestionBundle
            {
                Text = "",
                OptionA = "",
                OptionB = "",
                OptionC = "",
                CorrectIndex = 0
            });
        });
        public ICommand RemoveCommand => _removeCommand ??= new Infrastructure.RelayCommand(
            _ => { if (SelectedIndex >= 0 && SelectedIndex < Questions.Count) Questions.RemoveAt(SelectedIndex); },
            _ => SelectedIndex >= 0
        );

        public EditViewModel(IQuizStore store)
        {
            _store = store;
            Questions.CollectionChanged += OnQuestionsChanged;
        }

        private void OnQuestionsChanged(object? sender, NotifyCollectionChangedEventArgs e)
            => _saveCommand?.RaiseCanExecuteChanged();

        private async Task OpenAsync()
        {
            var dlg = new OpenFileDialog { Filter = "Quiz|*.json;*.xml;*.csv|JSON|*.json|XML|*.xml|CSV|*.csv" };
            if (dlg.ShowDialog() != true) return;

            var format = Path.GetExtension(dlg.FileName).ToLowerInvariant() switch
            { ".json" => QuizFormat.Json, ".xml" => QuizFormat.Xml, _ => QuizFormat.Csv };

            _working = await _store.LoadAsync(dlg.FileName, format).ConfigureAwait(false);

            Application.Current.Dispatcher.Invoke(() =>
            {
                QuizName = _working.Name;
                Questions.Clear();
                foreach (var q in _working.Questions) Questions.Add(q);
            });
        }

        private async Task SaveAsync()
        {
            _working = new QuizBundle { Name = QuizName, Questions = Questions.ToList() };
            var fileName = CreateViewModel.Sanitize(QuizName);
            await _store.SaveAsync(_working, fileName, QuizFormat.Json).ConfigureAwait(false);

            var fullPath = Path.Combine(AppPaths.Ensure(), fileName + ".json");
            Application.Current.Dispatcher.Invoke(() =>
                MessageBox.Show($"Sparat!\n\n{fullPath}", "Sparat (JSON)",
                    MessageBoxButton.OK, MessageBoxImage.Information));
        }
    }
}
