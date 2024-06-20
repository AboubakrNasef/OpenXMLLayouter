using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using OpenXMLLayouter.Models.Elements;
using Position = OpenXMLLayouter.Models.Elements.Position;


namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public partial class LayoutVisitor : IOpenXmlVisitor
    {
        public void Visit(OpenXmlElement openXmlElement)
        {
        //   openXmlElement.DumpConsole($"This is {openXmlElement.GetType().Name}");
        }
        public void Visit(Body body)
        {
           
          //  body.DumpConsole("This is Body");
        }
        public void Leave(OpenXmlElement openXmlElement)
        {
            //   openXmlElement.DumpConsole($"This is {openXmlElement.GetType().Name}");
        }
        public void Leave(Body body)
        {

            //  body.DumpConsole("This is Body");
        }
    }
}
