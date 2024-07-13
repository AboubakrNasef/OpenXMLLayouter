using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using Position = OpenXMLLayouter.Models.Graphics.Position;


namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public partial class LayoutVisitor : IOpenXmlVisitor
    {
        public void Visit(Run run)
        {
          // run.DumpConsole("run");
        }
        public void Visit(RunProperties runProperties)
        {
          //  runProperties.DumpConsole("runProps");
        }

        public void Leave(Run run)
        {
            // run.DumpConsole("run");
        }
        public void Leave(RunProperties runProperties)
        {
            //  runProperties.DumpConsole("runProps");
        }

    
    }
}
