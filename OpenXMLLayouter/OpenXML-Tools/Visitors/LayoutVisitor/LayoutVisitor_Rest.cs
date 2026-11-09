using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using Position = OpenXMLLayouter.Models.Position;


namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public partial class LayoutVisitor : IOpenXmlVisitor
    {
        public void Visit(Table table)
        {
            throw new NotSupportedException("Table layout is not supported yet.");
        }
        public void Visit(TableProperties tableProperties)
        {
           // tableProperties.DumpConsole("ttableProperties");
        }

        public void Leave(Table table)
        {
            // table.DumpConsole("table");
        }
        public void Leave(TableProperties tableProperties)
        {
            // tableProperties.DumpConsole("ttableProperties");
        }
    }
}
