using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public interface IOpenXmlVisitor
    {
        void Visit(OpenXmlElement openXmlElement);
        void Visit(Body body);
        void Visit(Table table);
        void Visit(Paragraph paragraph);
        void Visit(Run run);
        void Visit(Text text);
        void Visit(SectionProperties sectionProperties);
        void Visit(ParagraphProperties paragraphProperties);
        void Visit(TableProperties tableProperties);
        void Visit(RunProperties runProperties);
        void Visit(Indentation indentation);
        void Visit(SpacingBetweenLines spacingBetweenLines);
        void Visit(PageSize pageSize);
        void Visit(PageMargin pageMargin);
        void Visit(Columns columns);
        void Visit(DocGrid docGrid);
        void Visit(RunPropertiesDefault runPropertiesDefault);
        void Visit(ParagraphPropertiesDefault paragraphPropertiesDefault);

        void Leave(OpenXmlElement openXmlElement);
        void Leave(Body body);
        void Leave(Table table);
        void Leave(Paragraph paragraph);
        void Leave(Run run);
        void Leave(Text text);
        void Leave(SectionProperties sectionProperties);
        void Leave(ParagraphProperties paragraphProperties);
        void Leave(TableProperties tableProperties);
        void Leave(RunProperties runProperties);
        void Leave(Indentation indentation);
        void Leave(SpacingBetweenLines spacingBetweenLines);
        void Leave(PageSize pageSize);
        void Leave(PageMargin pageMargin);
        void Leave(Columns columns);
        void Leave(DocGrid docGrid);
        void Leave(RunPropertiesDefault runPropertiesDefault);
        void Leave(ParagraphPropertiesDefault paragraphPropertiesDefault);
    }
}
