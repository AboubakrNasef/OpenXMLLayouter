using DocumentFormat.OpenXml.Wordprocessing;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor
{
    public void Visit(Text text) => AddText(text.Text);
    public void Leave(Text text) { }
}
