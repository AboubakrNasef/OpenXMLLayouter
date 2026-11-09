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

    public void Visit(ParagraphProperties properties) { }

    private void ApplyParagraphProperties(DocumentFormat.OpenXml.OpenXmlElement? properties)
    {
        if (properties?.GetFirstChild<Indentation>() is { } indentation) Visit(indentation);
        if (properties?.GetFirstChild<SpacingBetweenLines>() is { } spacing) Visit(spacing);
    }

    public void Leave(Paragraph paragraph)
    {
        if (currentParagraphElement!.Children.Count == 0) AddText(string.Empty);
        FlowDoc.Add(currentParagraphElement!);
        currentParagraphElement = null;
    }
    public void Leave(ParagraphProperties properties) { }
}
