using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXMLLayouter.Visitors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors
{
    public static  class OpenXML_Extensions
    {
        public static void Accept(this OpenXmlElement element, IOpenXmlVisitor visitor)
        {
            VisitElement(element, visitor);
            foreach (var item in element.ChildElements)
            {
               item.Accept(visitor);
            }

            LeaveElement(element, visitor);
        }

        public static void Accept(this DocDefaults element, IOpenXmlVisitor visitor)
        {
            visitor.Visit(element);
            foreach (var item in element.ChildElements)
            {
                if (item is RunPropertiesDefault rpDef)
                {
                    rpDef.Accept(visitor);
                }
                else if (item is ParagraphPropertiesDefault PpDef)
                {
                    PpDef.Accept(visitor);
                }
                else
                {

                item.Accept(visitor);
                }
            }

            visitor.Leave(element);
        }
        public static void Accept(this RunPropertiesDefault element, IOpenXmlVisitor visitor)
        {
            visitor.Visit(element);
        

            visitor.Leave(element);
        }
        public static void Accept(this ParagraphPropertiesDefault element, IOpenXmlVisitor visitor)
        {
            visitor.Visit(element);


            visitor.Leave(element);
        }
        private static void VisitElement(OpenXmlElement element, IOpenXmlVisitor visitor)
        {
            switch (element)
            {
                case Body body: visitor.Visit(body); break;
                case Table table: visitor.Visit(table); break;
                case Paragraph paragraph: visitor.Visit(paragraph); break;
                case Run run: visitor.Visit(run); break;
                case Text text: visitor.Visit(text); break;
                case SectionProperties properties: visitor.Visit(properties); break;
                case ParagraphProperties properties: visitor.Visit(properties); break;
                case TableProperties properties: visitor.Visit(properties); break;
                case RunProperties properties: visitor.Visit(properties); break;
                case Indentation indentation: visitor.Visit(indentation); break;
                case SpacingBetweenLines spacing: visitor.Visit(spacing); break;
                case PageSize size: visitor.Visit(size); break;
                case PageMargin margin: visitor.Visit(margin); break;
                case Columns columns: visitor.Visit(columns); break;
                case DocGrid grid: visitor.Visit(grid); break;
                case RunPropertiesDefault properties: visitor.Visit(properties); break;
                case ParagraphPropertiesDefault properties: visitor.Visit(properties); break;
                default: visitor.Visit(element); break;
            }
        }

        private static void LeaveElement(OpenXmlElement element, IOpenXmlVisitor visitor)
        {
            switch (element)
            {
                case Body body: visitor.Leave(body); break;
                case Table table: visitor.Leave(table); break;
                case Paragraph paragraph: visitor.Leave(paragraph); break;
                case Run run: visitor.Leave(run); break;
                case Text text: visitor.Leave(text); break;
                case SectionProperties properties: visitor.Leave(properties); break;
                case ParagraphProperties properties: visitor.Leave(properties); break;
                case TableProperties properties: visitor.Leave(properties); break;
                case RunProperties properties: visitor.Leave(properties); break;
                case Indentation indentation: visitor.Leave(indentation); break;
                case SpacingBetweenLines spacing: visitor.Leave(spacing); break;
                case PageSize size: visitor.Leave(size); break;
                case PageMargin margin: visitor.Leave(margin); break;
                case Columns columns: visitor.Leave(columns); break;
                case DocGrid grid: visitor.Leave(grid); break;
                case RunPropertiesDefault properties: visitor.Leave(properties); break;
                case ParagraphPropertiesDefault properties: visitor.Leave(properties); break;
                default: visitor.Leave(element); break;
            }
        }

        public static void Accept(this WordprocessingDocument  document, IOpenXmlVisitor visitor)
        {
            ArgumentNullException.ThrowIfNull(document);
            ArgumentNullException.ThrowIfNull(visitor);
            var main = document.MainDocumentPart
                ?? throw new InvalidDataException("The document has no main document part.");
            var body = main.Document?.Body
                ?? throw new InvalidDataException("The document has no body.");
            var defaults = main.StyleDefinitionsPart?.Styles?.GetFirstChild<DocDefaults>();
            // Visit empty defaults too, so a reused visitor cannot retain another document's formatting.
            (defaults?.GetFirstChild<RunPropertiesDefault>() ?? new RunPropertiesDefault()).Accept(visitor);
            (defaults?.GetFirstChild<ParagraphPropertiesDefault>() ?? new ParagraphPropertiesDefault()).Accept(visitor);
            (main.DocumentSettingsPart?.Settings?.GetFirstChild<DefaultTabStop>()
                ?? new DefaultTabStop { Val = 720 }).Accept(visitor);
            body.Accept(visitor);
        }


    
    }
}
