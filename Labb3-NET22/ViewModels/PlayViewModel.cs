using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Labb3_NET22.Core;

namespace Labb3_NET22.ViewModels
{
    public sealed class PlayViewModel : Infrastructure.ViewModelBase
    {
        // === Listan över filer i AppData ===
        public sealed class QuizFileItem
        {
            public string Name { get; init; } = "";
            public string FullPath { get; init; } = "";
            public override string ToString() => Name;
        }

        private readonly IQuizStore _store;
        private readonly Random _rng = new();

        private QuizBundle? _bundle;
        private int[] _order = Array.Empty<int>();
        private int _pos = -1, _correct = 0, _answered = 0;
        private int _selectedIndex = -1;

        public ObservableCollection<QuizFileItem> Files { get; } = new();
        private QuizFileItem? _selectedFile;
        public QuizFileItem? SelectedFile
        {
            get => _selectedFile;
            set
            {
                if (_selectedFile != value)
                {
                    _selectedFile = value;
                    Raise(nameof(SelectedFile));
                    _ = LoadSelectedFileAsync(); // fire-and-forget (uppdaterar StartCommand efter laddning)
                }
            }
        }

        public ObservableCollection<string> Categories { get; } = new();
        public ObservableCollection<string> SelectedCategories { get; } = new();

        public string QuizName { get; private set; } = "";
        public string QuestionText { get; private set; } = "";
        public string ImagePreviewPath { get; private set; } = "";
        public string[] Options { get; private set; } = new string[3];

        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (_selectedIndex != value)
                {
                    _selectedIndex = value;
                    Raise(nameof(SelectedIndex));
                    _answerCommand?.RaiseCanExecuteChanged();
                }
            }
        }

        public string ScoreText => $"Rätt: {_correct} / {_answered} ({QuizEngine.Score(_correct,_answered).percent}%)";

        private Infrastructure.RelayCommand? _refreshCommand;
        private Infrastructure.RelayCommand? _startCommand;
        private Infrastructure.RelayCommand? _answerCommand;
        private Infrastructure.RelayCommand? _nextCommand;

        public ICommand RefreshCommand => _refreshCommand ??= new Infrastructure.RelayCommand(_ => RefreshFiles());
        public ICommand StartCommand   => _startCommand   ??= new Infrastructure.RelayCommand(async _ => await StartAsync(), _ => _bundle != null && _bundle.Questions.Count > 0);
        public ICommand AnswerCommand  => _answerCommand  ??= new Infrastructure.RelayCommand(_ => Answer(), _ => SelectedIndex >= 0);
        public ICommand NextCommand    => _nextCommand    ??= new Infrastructure.RelayCommand(_ => Next(), _ => _bundle != null);

        public PlayViewModel(IQuizStore store) => _store = store;

        // Anropas från View (Loaded) och via "Uppdatera"-knapp
        public void RefreshFiles()
        {
            var root = AppPaths.Ensure();
            var all = Directory.Exists(root)
                ? Directory.EnumerateFiles(root, "*.*")
                    .Where(p => p.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
                             || p.EndsWith(".xml",  StringComparison.OrdinalIgnoreCase)
                             || p.EndsWith(".csv",  StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                    .ToList()
                : new System.Collections.Generic.List<string>();

            Files.Clear();
            foreach (var path in all)
                Files.Add(new QuizFileItem { Name = System.IO.Path.GetFileName(path), FullPath = path });

            if (Files.Count > 0 && SelectedFile == null)
                SelectedFile = Files[0]; // auto-välj första filen
        }

        private async Task LoadSelectedFileAsync()
        {
            if (SelectedFile == null) return;
            var path = SelectedFile.FullPath;
            var format = Path.GetExtension(path).ToLowerInvariant() switch
            { ".json" => QuizFormat.Json, ".xml" => QuizFormat.Xml, _ => QuizFormat.Csv };

            _bundle = await _store.LoadAsync(path, format).ConfigureAwait(false);

            QuizName = _bundle.Name; Raise(nameof(QuizName));

            Categories.Clear();
            foreach (var c in _bundle.Questions.Select(q => q.Category).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().OrderBy(c => c))
                Categories.Add(c!);

            SelectedCategories.Clear();
            Reset();
            _startCommand?.RaiseCanExecuteChanged();
            _nextCommand?.RaiseCanExecuteChanged();
        }

        public void SetSelectedCategories(System.Collections.IList selected)
        {
            SelectedCategories.Clear();
            foreach (var s in selected) if (s is string str) SelectedCategories.Add(str);
        }

        private void Reset()
        {
            _pos = -1; _correct = 0; _answered = 0; SelectedIndex = -1;
            QuestionText = ""; ImagePreviewPath = ""; Options = new string[3];
            Raise(nameof(ScoreText)); Raise(nameof(QuestionText)); Raise(nameof(ImagePreviewPath)); Raise(nameof(Options));
        }

        private async Task StartAsync()
        {
            if (_bundle == null) return;

            var pool = _bundle.Questions.Select((q, i) => (q, i))
                .Where(qi => SelectedCategories.Count == 0 || (qi.q.Category != null && SelectedCategories.Contains(qi.q.Category)))
                .Select(qi => qi.i).ToArray();

            if (pool.Length == 0) pool = Enumerable.Range(0, _bundle.Questions.Count).ToArray();

            _order = QuizEngine.ShuffleIndexes(pool.Length, _rng).Select(k => pool[k]).ToArray();
            _pos = -1; _correct = 0; _answered = 0; SelectedIndex = -1;
            Raise(nameof(ScoreText));
            Next();

            await Task.CompletedTask;
        }

        private void Next()
        {
            if (_bundle == null || _order.Length == 0) return;
            _pos++;
            if (_pos >= _order.Length)
            {
                QuestionText = "Slut på frågor";
                Raise(nameof(QuestionText));
                return;
            }

            var q = _bundle.Questions[_order[_pos]];
            QuestionText = q.Text; ImagePreviewPath = q.ImagePath ?? "";
            var list = q.ToOptionsList();
            Options = new[]
            {
                list.ElementAtOrDefault(0) ?? "",
                list.ElementAtOrDefault(1) ?? "",
                list.ElementAtOrDefault(2) ?? ""
            };
            SelectedIndex = -1;

            Raise(nameof(QuestionText)); Raise(nameof(ImagePreviewPath)); Raise(nameof(Options));
        }

        private void Answer()
        {
            if (_bundle == null || _pos < 0) return;
            var q = _bundle.Questions[_order[_pos]];
            _answered++; if (SelectedIndex == q.CorrectIndex) _correct++;
            Raise(nameof(ScoreText));
        }
    }
}
