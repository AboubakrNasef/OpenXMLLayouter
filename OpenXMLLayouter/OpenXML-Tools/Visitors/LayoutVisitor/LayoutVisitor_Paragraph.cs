using DocumentFormat.OpenXml.Wordprocessing;
using OpenXMLLayouter.Models.Elements;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor
{
    public void Visit(Paragraph paragraph)
    {
        if (currentParagraphElement is not null)
            throw new NotSupportedException("Nested paragraphs are not supported.");
        currentParagraphElement = new ParagraphElement();
        ApplyParagraphProperties(defaultParagraphProperties);
    }

    public void Visit(ParagraphProperties properties) => ApplyTabStops(properties.GetFirstChild<Tabs>());

    private void ApplyParagraphProperties(DocumentFormat.OpenXml.OpenXmlElement? properties)
    {
        if (properties?.GetFirstChild<Indentation>() is { } indentation) Visit(indentation);
        if (properties?.GetFirstChild<SpacingBetweenLines>() is { } spacing) Visit(spacing);
        ApplyTabStops(properties?.GetFirstChild<Tabs>());
    }

    private void ApplyTabStops(Tabs? tabs)
    {
        if (tabs is null || currentParagraphElement is null) return;
        foreach (var stop in tabs.Elements<TabStop>())
        {
            var position = (stop.Position?.Value
                ?? throw new InvalidDataException("A custom tab stop must have a position.")) / 20.0;
            if (stop.Val?.Value == TabStopValues.Clear)
            {
                currentParagraphElement.CustomTabStops.Remove(position);
                continue;
            }
            if (stop.Val is null || (stop.Val.Value != TabStopValues.Left && stop.Val.Value != TabStopValues.Start))
                throw new NotSupportedException("Only left-aligned custom tab stops are supported.");
            if (stop.Leader is not null && stop.Leader.Value != TabStopLeaderCharValues.None)
                throw new NotSupportedException("Tab leaders are not supported.");
            currentParagraphElement.CustomTabStops.Add(position);
        }
    }

    public void Leave(Paragraph paragraph)
    {
        if (currentParagraphElement!.Children.Count == 0) AddText(string.Empty);
        FlowDoc.Add(currentParagraphElement!);
        currentParagraphElement = null;
    }
    public void Leave(ParagraphProperties properties) { }
}
