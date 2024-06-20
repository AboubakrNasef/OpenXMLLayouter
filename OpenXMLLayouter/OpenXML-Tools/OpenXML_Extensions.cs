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



        public static void Accept(this WordprocessingDocument  document, IOpenXmlVisitor visitor)
        {

            document.MainDocumentPart.Document.Body.Accept(visitor);
        }


    
    }
}
