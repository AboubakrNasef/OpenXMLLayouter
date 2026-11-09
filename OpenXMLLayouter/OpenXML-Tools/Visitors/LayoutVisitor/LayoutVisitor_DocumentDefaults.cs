using DocumentFormat.OpenXml.Wordprocessing;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor
{
    public void Visit(RunPropertiesDefault properties) => defaultRunProperties = properties.RunPropertiesBaseStyle;
    public void Visit(ParagraphPropertiesDefault properties) => defaultParagraphProperties = properties.ParagraphPropertiesBaseStyle;
    public void Leave(RunPropertiesDefault properties) { }
    public void Leave(ParagraphPropertiesDefault properties) { }
}
