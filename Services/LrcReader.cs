using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using MusicEdge.Models;

namespace MusicEdge.Services;

internal static partial class LrcReader
{
    [GeneratedRegex(@"\G\[(?<min>[0-9]{1,4}):(?<sec>[0-5][0-9])(?:[.:](?<frac>[0-9]{1,3}))?\]\s*")]
    private static partial Regex Timestamp();

    [GeneratedRegex(@"^\[offset:\s*([+-]?[0-9]{1,8})\]$", RegexOptions.IgnoreCase)]
    private static partial Regex Offset();

    public static IReadOnlyList<LyricLine> Read(string path)
    {
        using var stream = File.OpenRead(path);
        if (stream.Length > 1024 * 1024)
            throw new InvalidDataException("请选择不超过 1 MB 的歌词文件");
        using var reader = new StreamReader(stream, new UTF8Encoding(false, true));
        return Parse(reader.ReadToEnd());
    }

    internal static IReadOnlyList<LyricLine> Parse(string content)
    {
        int offset = 0;
        var entries = new List<(int Ms, string Text)>();
        using var reader = new StringReader(content);
        while (reader.ReadLine() is { } raw)
        {
            string line = raw.Trim();
            var tag = Offset().Match(line);
            if (tag.Success)
            {
                offset = int.Parse(tag.Groups[1].Value, CultureInfo.InvariantCulture);
                continue;
            }

            int end = 0;
            var times = new List<int>();
            for (var match = Timestamp().Match(line); match.Success; match = match.NextMatch())
            {
                int minutes = int.Parse(match.Groups["min"].Value, CultureInfo.InvariantCulture);
                int seconds = int.Parse(match.Groups["sec"].Value, CultureInfo.InvariantCulture);
                int ms = int.Parse(match.Groups["frac"].Value.PadRight(3, '0'), CultureInfo.InvariantCulture);
                times.Add((minutes * 60 + seconds) * 1000 + ms);
                end = match.Index + match.Length;
            }
            if (end == 0 || end == line.Length) continue;
            string text = line[end..];
            foreach (int time in times) entries.Add((time, text));
        }

        if (entries.Count == 0) throw new InvalidDataException("没有找到带时间戳的歌词");
        // A positive LRC offset advances presentation. Keep the user's adjustment separate.
        return entries.GroupBy(item => item.Ms).OrderBy(group => group.Key)
            .Select(group => new LyricLine
            {
                Start = TimeSpan.FromMilliseconds(group.Key - offset),
                Text = group.First().Text,
                Translation = group.Select(item => item.Text).FirstOrDefault(text => text != group.First().Text) ?? ""
            }).ToArray();
    }
}
