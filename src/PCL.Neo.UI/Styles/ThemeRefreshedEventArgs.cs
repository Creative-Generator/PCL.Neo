namespace PCL.Neo.UI.Styles;

public class ThemeRefreshedEventArgs(NeoColorPalette palette) : EventArgs
{
    public NeoColorPalette Palette { get; } = palette;
}