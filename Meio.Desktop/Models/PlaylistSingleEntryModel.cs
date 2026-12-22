using Avalonia.Media;

namespace Meio.desktop.Models;

public class PlaylistSingleEntryModel(string trackIndex, Brush cover, string title, string duration)
{
    public string TrackIndex { get; set; } = trackIndex;

    public string Title { get; set; } = title;

    public string Duration { get; set; } = duration;

    public Brush Cover { get; set; } = cover;
}