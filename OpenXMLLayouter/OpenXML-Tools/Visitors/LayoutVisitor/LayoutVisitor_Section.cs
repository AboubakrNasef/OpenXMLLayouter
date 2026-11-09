using DocumentFormat.OpenXml.Wordprocessing;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor
{
    public void Visit(SectionProperties properties) { }
    public void Visit(PageSize size)
    {
        if (size.Width?.Value is { } width) FlowDoc.PageWidth = width / 20.0;
    }
    public void Visit(PageMargin margin)
    {
        if (margin.Left?.Value is { } left) FlowDoc.MarginLeft = left / 20.0;
        if (margin.Right?.Value is { } right) FlowDoc.MarginRight = right / 20.0;
        if (margin.Top?.Value is { } top) FlowDoc.MarginTop = top / 20.0;
    }
    public void Visit(Columns columns)
    {
        if (columns.ColumnCount?.Value > 1 || columns.ChildElements.Count > 1)
            throw new NotSupportedException("Multiple columns are not supported.");
    }
    public void Visit(DocGrid grid) { }
    public void Leave(SectionProperties properties) { }
    public void Leave(PageSize size) { }
    public void Leave(PageMargin margin) { }
    public void Leave(Columns columns) { }
    public void Leave(DocGrid grid) { }
}
