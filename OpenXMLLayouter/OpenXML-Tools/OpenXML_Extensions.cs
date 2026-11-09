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
            visitor.Visit((dynamic)element); 
            foreach (var item in element.ChildElements)
            {
               item.Accept(visitor);
            }

            visitor.Leave((dynamic)element);
        }

        public static void Accept(this DocDefaults element, IOpenXmlVisitor visitor)
        {
            visitor.Visit((dynamic)element);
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

            visitor.Leave((dynamic)element);
        }
        public static void Accept(this RunPropertiesDefault element, IOpenXmlVisitor visitor)
        {
            visitor.Visit((dynamic)element);
        

            visitor.Leave((dynamic)element);
        }
        public static void Accept(this ParagraphPropertiesDefault element, IOpenXmlVisitor visitor)
        {
            visitor.Visit((dynamic)element);


            visitor.Leave((dynamic)element);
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
            body.Accept(visitor);
        }


    
    }
}
