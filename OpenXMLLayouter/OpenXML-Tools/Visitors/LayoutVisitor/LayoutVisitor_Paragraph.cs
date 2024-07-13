using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using OpenXMLLayouter.Models;
using OpenXMLLayouter.Models.Elements;
using Position = OpenXMLLayouter.Models.Graphics.Position;


namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public partial class LayoutVisitor : IOpenXmlVisitor
    {
        public void Visit(Paragraph paragraph)
        {
            currentParagraphElement = new ParagraphElement();
        }
        public void Visit(ParagraphProperties paragraphProperties)
        {
            paragraphProperties.DumpConsole("parag props");
        }
        public void Leave(Paragraph paragraph)
        {
           FlowDoc.Add(currentParagraphElement);
           currentPosition = new Position(0,currentPosition.Y);
        }
        public void Leave(ParagraphProperties paragraphProperties)
        {
            //  paragraphProperties.DumpConsole("parag props");
        }

    }
}
