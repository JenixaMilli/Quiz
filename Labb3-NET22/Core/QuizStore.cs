using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using System.Xml.Serialization;

namespace Labb3_NET22.Core
{
    public interface IQuizStore
    {
        Task SaveAsync(QuizBundle bundle, string fileNameWithoutExt, QuizFormat format, CancellationToken ct = default);
        Task<QuizBundle> LoadAsync(string filePath, QuizFormat format, CancellationToken ct = default);
    }

    public sealed class QuizStore : IQuizStore
    {
        public async Task SaveAsync(QuizBundle bundle, string name, QuizFormat format, CancellationToken ct = default)
        {
            AppPaths.Ensure();
            var path = Path.Combine(AppPaths.Root, name + Ext(format));
            switch (format)
            {
                case QuizFormat.Json: await SaveJsonAsync(bundle, path, ct); break;
                case QuizFormat.Xml:  await SaveXmlAsync(bundle, path, ct);  break;
                case QuizFormat.Csv:  await SaveCsvAsync(bundle, path, ct);  break;
                default: throw new NotSupportedException();
            }
        }

        public async Task<QuizBundle> LoadAsync(string filePath, QuizFormat format, CancellationToken ct = default)
            => format switch
            {
                QuizFormat.Json => await LoadJsonAsync(filePath, ct),
                QuizFormat.Xml  => await LoadXmlAsync(filePath, ct),
                QuizFormat.Csv  => await LoadCsvAsync(filePath, ct),
                _ => throw new NotSupportedException()
            };

        static string Ext(QuizFormat f) => f switch { QuizFormat.Json => ".json", QuizFormat.Xml => ".xml", _ => ".csv" };

        // JSON
        static async Task SaveJsonAsync(QuizBundle b, string path, CancellationToken ct)
        {
            var opts = new JsonSerializerOptions{ WriteIndented = true };
            await using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync:true);
            await JsonSerializer.SerializeAsync(fs, b, opts, ct);
        }
        static async Task<QuizBundle> LoadJsonAsync(string path, CancellationToken ct)
        {
            await using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync:true);
            return (await JsonSerializer.DeserializeAsync<QuizBundle>(fs, cancellationToken: ct)) ?? new QuizBundle();
        }

        // XML
        static async Task SaveXmlAsync(QuizBundle b, string path, CancellationToken ct)
        {
            var xs = new XmlSerializer(typeof(QuizBundle));
            await using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync:true);
            await Task.Run(() => xs.Serialize(fs, b), ct);
        }
        static async Task<QuizBundle> LoadXmlAsync(string path, CancellationToken ct)
        {
            var xs = new XmlSerializer(typeof(QuizBundle));
            await using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync:true);
            return await Task.Run(() => (QuizBundle)(xs.Deserialize(fs) ?? new QuizBundle()), ct);
        }

        // CSV (Text;A;B;C;CorrectIndex;Category;ImagePath)
        static async Task SaveCsvAsync(QuizBundle b, string path, CancellationToken ct)
        {
            await using var sw = new StreamWriter(new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true));
            await sw.WriteLineAsync($"# {b.Name}");
            foreach (var q in b.Questions)
            {
                var line = string.Join(';', new[]{
                    q.Text,
                    q.OptionA ?? "",
                    q.OptionB ?? "",
                    q.OptionC ?? "",
                    q.CorrectIndex.ToString(),
                    q.Category ?? "",
                    q.ImagePath ?? ""
                });
                await sw.WriteLineAsync(line);
            }
        }
        static async Task<QuizBundle> LoadCsvAsync(string path, CancellationToken ct)
        {
            var lines = await File.ReadAllLinesAsync(path, ct);
            var bundle = new QuizBundle{ Name = lines.FirstOrDefault()?.TrimStart('#',' ') ?? "Quiz" };
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                bundle.Questions.Add(new QuestionBundle{
                    Text = p.ElementAtOrDefault(0) ?? "",
                    OptionA = p.ElementAtOrDefault(1) ?? "",
                    OptionB = p.ElementAtOrDefault(2) ?? "",
                    OptionC = p.ElementAtOrDefault(3) ?? "",
                    CorrectIndex = int.TryParse(p.ElementAtOrDefault(4), out var idx) ? idx : 0,
                    Category = p.ElementAtOrDefault(5),
                    ImagePath = p.ElementAtOrDefault(6)
                });
            }
            return bundle;
        }
    }
}
