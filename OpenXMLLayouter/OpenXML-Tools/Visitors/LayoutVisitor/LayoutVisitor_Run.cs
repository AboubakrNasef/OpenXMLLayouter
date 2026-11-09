using DocumentFormat.OpenXml.Wordprocessing;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor
{
    public void Visit(Run run) => currentRunProperties = run.RunProperties;
    public void Leave(Run run) => currentRunProperties = null;
    public void Visit(RunProperties properties) { }
    public void Leave(RunProperties properties) { }
}
