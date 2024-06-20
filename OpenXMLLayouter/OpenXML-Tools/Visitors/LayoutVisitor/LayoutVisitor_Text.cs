using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using OpenXMLLayouter.Models.Elements;
using Position = OpenXMLLayouter.Models.Elements.Position;


namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public partial class LayoutVisitor : IOpenXmlVisitor
    {
        public void Visit(Text text)
        {
         var   currentTextElement = new TextElement() { TopLeftPosition=currentPosition,Value=text.Text};
            currentParagraphElement.Add(currentTextElement);
       
        
        }
        public void Leave(Text text)
        {
           // currentPosition = new Position();
        }
    }
}
