using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using OpenXMLLayouter.Models.Elements;
using OpenXMLLayouter.Utils;
using Position = OpenXMLLayouter.Models.Elements.Position;


namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public partial class LayoutVisitor : IOpenXmlVisitor
    {
        public void Visit(SectionProperties sectionProperties)
        {
            sectionProperties.DumpConsole("sectionprops visit");
        }
        public void Visit(PageSize pageSize)
        {
        
        }
        public void Visit(PageMargin pageMargin)
        {
            var topValue = OpenXML_Utils.GetPageMarginTopAsInch(pageMargin);
            var leftValue = OpenXML_Utils.GetPageMarginLeftAsInch(pageMargin);
            foreach (var item in FlowDoc.Children)
            {
                item.AdjustPosition(topValue, leftValue);   
           
            }
        }
        public void Visit(Columns columns)
        {
           // columns.DumpConsole("columns");
        }
        public void Visit(DocGrid docGrid)
        {
          //  docGrid.DumpConsole("docGrid");
        }


        public void Leave(SectionProperties sectionProperties)
        {
            
        }
        public void Leave(PageSize pageSize)
        {
             // pageSize.DumpConsole("pageSize leave");
        }
        public void Leave(PageMargin pageMargin)
        {
            //  pageMargin.DumpConsole("pageMargin");
        }
        public void Leave(Columns columns)
        {
            // columns.DumpConsole("columns");
        }
        public void Leave(DocGrid docGrid)
        {
            //  docGrid.DumpConsole("docGrid");
        }
    }
}
