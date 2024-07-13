using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using OpenXMLLayouter.Utils;
using Position = OpenXMLLayouter.Models.Graphics.Position;


namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public partial class LayoutVisitor : IOpenXmlVisitor
    {

        public void Visit(Indentation indentation)
        {
            indentation.DumpConsole("indentation");
            var leftIndent =  OpenXML_Utils.StringValueToDouble(indentation.Left);
            leftIndent += OpenXML_Utils.StringValueToDouble(indentation.FirstLine); 
            
            currentPosition = new Position(currentPosition.X + leftIndent, currentPosition.Y);
        }
        public void Visit(SpacingBetweenLines spacingBetweenLines)
        {
            spacingBetweenLines.DumpConsole("spacing betweenlines");
        }

        public void Leave(Indentation indentation)
        {
   
    
        }
        public void Leave(SpacingBetweenLines spacingBetweenLines)
        {
            spacingBetweenLines.DumpConsole("spacing betweenlines");
        }
    }
}
