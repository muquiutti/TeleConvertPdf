namespace TeleConvertePdf.Models;

public record PageSettings
{
    public int LinesPerPage { get; init; } = 45;
    public double LineHeight { get; init; } = 15;
    public double PageHeight { get; init; } = 792;
    public double PageWidth { get; init; } = 612;
    public double TopMargin { get; init; } = 750;
    public double BottomMargin { get; init; } = 50;
    public double LeftMargin { get; init; } = 72;
    public double RightMargin { get; init; } = 72;
    public double CharWidth { get; init; } = 6;
    
    public double UsableWidth => PageWidth - LeftMargin - RightMargin;
}