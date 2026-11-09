using DocumentFormat.OpenXml.Wordprocessing;
using OpenXMLLayouter.Models;
using OpenXMLLayouter.Models.Elements;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor : IOpenXmlVisitor
{
    public FlowDoc FlowDoc { get; private set; } = new();
    private ParagraphElement? currentParagraphElement;
    private RunPropertiesBaseStyle? defaultRunProperties;
    private ParagraphPropertiesBaseStyle? defaultParagraphProperties;
    private RunProperties? currentRunProperties;
    private double defaultTabStop = 36;

    private void AddText(string value)
    {
        if (currentParagraphElement is null)
            throw new InvalidDataException("Text must belong to a paragraph.");
        var defaults = defaultRunProperties;
        var properties = currentRunProperties;
        var size = properties?.GetFirstChild<FontSize>()?.Val?.Value
            ?? defaults?.GetFirstChild<FontSize>()?.Val?.Value;
        var fontSize = size is null ? 11 : double.Parse(size, System.Globalization.CultureInfo.InvariantCulture) / 2;
        if (!double.IsFinite(fontSize) || fontSize <= 0 || fontSize > 1638)
            throw new InvalidDataException("Font size must be between 0 and 1638 points.");
        currentParagraphElement.Add(new TextElement
        {
            Value = value,
            FontSize = fontSize,
            FontFamily = properties?.GetFirstChild<RunFonts>()?.Ascii?.Value
                ?? defaults?.GetFirstChild<RunFonts>()?.Ascii?.Value ?? "Calibri",
            Bold = IsEnabled(properties?.GetFirstChild<Bold>() ?? defaults?.GetFirstChild<Bold>()),
            Italic = IsEnabled(properties?.GetFirstChild<Italic>() ?? defaults?.GetFirstChild<Italic>())
        });
    }

    private static bool IsEnabled(OnOffType? value) => value is not null && (value.Val?.Value ?? true);
}
