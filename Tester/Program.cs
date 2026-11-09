using DocumentFormat.OpenXml.Packaging;
using OpenXMLLayouter.Models.Elements;
using OpenXMLLayouter.OpenXML_Tools.Visitors;
using OpenXMLLayouter.Pdf;


var filePath = args.Length > 0 ? args[0] : "Hello.docx";
using var document = WordprocessingDocument.Open(filePath, false);
var visitor = new LayoutVisitor();
document.Accept(visitor);

    PdfExporter.Save(visitor.FlowDoc, "Hello.pdf");
    Console.WriteLine($"PDF saved to {Path.GetFullPath("Hello.pdf")}");
