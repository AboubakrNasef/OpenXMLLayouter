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

        public FlowDoc FlowDoc { get; set; }
        public Position  currentPosition { get; set; }
        public ParagraphElement  currentParagraphElement { get; set; }

        public LayoutVisitor()
        {
            FlowDoc = new();
            currentPosition = new ();
           
        }
    }
}
