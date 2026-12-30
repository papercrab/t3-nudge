using System.Globalization;
using Avalonia;

namespace T3Nudge;

/// <summary>
/// Where the user dragged the pop-up. The center finds the screen it was left on. The
/// shares, 0 to 1, say how far across and down that screen it sits, so it keeps its
/// place when the pop-up or the screen changes size.
/// </summary>
internal sealed record PopupPlace(PixelPoint Center, double Across, double Down)
{
    public static PopupPlace Of(PixelRect popup, PixelRect area) => new(
        popup.Center,
        Share(popup.X - area.X, area.Width - popup.Width),
        Share(popup.Y - area.Y, area.Height - popup.Height));

    /// <summary>The top-left corner for a pop-up of this size. Always inside the area.</summary>
    public PixelPoint In(PixelRect area, PixelSize popup) => new(
        area.X + (int)Math.Round(Across * Math.Max(0, area.Width - popup.Width)),
        area.Y + (int)Math.Round(Down * Math.Max(0, area.Height - popup.Height)));

    public static PopupPlace? Parse(string text)
    {
        var parts = text.Split(' ');
        return parts.Length == 4
            && int.TryParse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var x)
            && int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var y)
            && double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var across)
            && double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var down)
            && across is >= 0 and <= 1
            && down is >= 0 and <= 1
                ? new PopupPlace(new PixelPoint(x, y), across, down)
                : null;
    }

    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{Center.X} {Center.Y} {Across:0.#####} {Down:0.#####}");

    private static double Share(int offset, int room) => room <= 0 ? 0 : Math.Clamp((double)offset / room, 0, 1);
}
