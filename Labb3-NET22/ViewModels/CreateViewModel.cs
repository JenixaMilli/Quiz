using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Labb3_NET22.Core;

namespace Labb3_NET22.ViewModels
{
    public sealed class CreateViewModel : Infrastructure.ViewModelBase
    {
        private readonly IQuizStore _store;
        private string _quizName = "";

        public string QuizName
        {
            get => _quizName;
            set { Set(ref _quizName, value); _saveJsonCommand?.RaiseCanExecuteChanged(); }
        }

        public ObservableCollection<QuestionBundle> Draft { get; } = new();

        private Infrastructure.RelayCommand? _addQuestionCommand;
        private Infrastructure.RelayCommand? _saveJsonCommand;

        public ICommand AddQuestionCommand => _addQuestionCommand ??= new Infrastructure.RelayCommand(_ =>
        {
            Draft.Add(new QuestionBundle
            {
                Text = "",
                OptionA = "",
                OptionB = "",
                OptionC = "",
                CorrectIndex = 0
            });
        });

        public ICommand SaveJsonCommand => _saveJsonCommand ??= new Infrastructure.RelayCommand(
            execAsync: async _ => await SaveAsync(),
            can: _ => Draft.Count > 0 && !string.IsNullOrWhiteSpace(QuizName)
        );

        public CreateViewModel(IQuizStore store)
        {
            _store = store;
            Draft.CollectionChanged += OnDraftChanged;
        }

        private void OnDraftChanged(object? sender, NotifyCollectionChangedEventArgs e)
            => _saveJsonCommand?.RaiseCanExecuteChanged();

        private async Task SaveAsync()
        {
            var bundle = new QuizBundle { Name = QuizName, Questions = Draft.ToList() };
            var fileName = Sanitize(QuizName);
            await _store.SaveAsync(bundle, fileName, QuizFormat.Json).ConfigureAwait(false);

            var fullPath = Path.Combine(AppPaths.Ensure(), fileName + ".json");
            Application.Current.Dispatcher.Invoke(() =>
                MessageBox.Show($"Sparat!\n\n{fullPath}", "Sparat (JSON)",
                    MessageBoxButton.OK, MessageBoxImage.Information));
        }

        public static string Sanitize(string s) =>
            string.Join("_", s.Split(Path.GetInvalidFileNameChars(), System.StringSplitOptions.RemoveEmptyEntries));
    }
}
