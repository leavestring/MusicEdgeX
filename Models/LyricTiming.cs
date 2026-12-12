namespace MusicEdge.Models;

internal static class LyricTiming
{
    public static TimeSpan SeekTarget(LyricLine line, int offsetMs, TimeSpan duration)
    {
        long ticks = line.Start.Ticks - TimeSpan.FromMilliseconds(offsetMs).Ticks;
        return TimeSpan.FromTicks(Math.Clamp(ticks, 0, duration.Ticks));
    }

    public static int FindLine(IReadOnlyList<LyricLine> lyrics, TimeSpan position, int offsetMs)
    {
        double milliseconds = position.TotalMilliseconds + offsetMs;
        int low = 0;
        int high = lyrics.Count;
        while (low < high)
        {
            int middle = low + (high - low) / 2;
            if (lyrics[middle].Start.TotalMilliseconds <= milliseconds)
                low = middle + 1;
            else
                high = middle;
        }
        return low - 1;
    }
}
