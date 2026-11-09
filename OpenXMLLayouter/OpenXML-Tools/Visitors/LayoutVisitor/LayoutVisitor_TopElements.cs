using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXMLLayouter.Layout;
using OpenXMLLayouter.Models;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor
{
    public void Visit(OpenXmlElement element)
    {
        if (element is Break lineBreak)
        {
            if (lineBreak.Type is not null && lineBreak.Type.Value != BreakValues.TextWrapping)
                throw new NotSupportedException("Page and column breaks are not supported.");
            AddText("\n");
        }
        else if (element is CarriageReturn) AddText("\n");
        else if (element is TabChar) AddText("\t");
        else if (element is DefaultTabStop tabStop)
        {
            defaultTabStop = (tabStop.Val?.Value ?? 720) / 20.0;
            if (defaultTabStop <= 0)
                throw new InvalidDataException("The default tab interval must be positive.");
        }
        else if (element is PageBreakBefore pageBreak && IsEnabled(pageBreak))
            throw new NotSupportedException("Page breaks are not supported.");
        else if (element is Drawing or Picture or AltChunk or SymbolChar)
            throw new NotSupportedException($"Layout for {element.LocalName} is not supported.");
    }
    public void Visit(Body body)
    {
        FlowDoc = new FlowDoc { DefaultTabStop = defaultTabStop };
        currentParagraphElement = null;
        currentRunProperties = null;
        if (body.Descendants<SectionProperties>().Count() > 1)
            throw new NotSupportedException("Only single-section documents are supported.");
    }
    public void Leave(OpenXmlElement element) { }
    public void Leave(Body body) => FlowLayout.Arrange(FlowDoc);
}
