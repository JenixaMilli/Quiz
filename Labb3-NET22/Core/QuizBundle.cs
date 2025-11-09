// Core/QuizBundle.cs
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Labb3_NET22.Core
{
    public sealed class QuizBundle
    {
        public string Name { get; set; } = string.Empty;
        public List<QuestionBundle> Questions { get; set; } = new();
        public string? DefaultCategory { get; set; }
    }

    public sealed class QuestionBundle : INotifyPropertyChanged
    {
        private string _text = "";
        private string _optionA = "";
        private string _optionB = "";
        private string _optionC = "";
        private int _correctIndex;
        private string? _category;
        private string? _imagePath;

        public string Text { get => _text; set { _text = value; OnChanged(); } }
        public string OptionA { get => _optionA; set { _optionA = value; OnChanged(); } }
        public string OptionB { get => _optionB; set { _optionB = value; OnChanged(); } }
        public string OptionC { get => _optionC; set { _optionC = value; OnChanged(); } }
        public int CorrectIndex { get => _correctIndex; set { _correctIndex = value; OnChanged(); } }
        public string? Category { get => _category; set { _category = value; OnChanged(); } }
        public string? ImagePath { get => _imagePath; set { _imagePath = value; OnChanged(); } }

        // Hjälpmetod för lagring/spel
        public List<string> ToOptionsList() => new() { OptionA ?? "", OptionB ?? "", OptionC ?? "" };

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnChanged([CallerMemberName] string? n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}