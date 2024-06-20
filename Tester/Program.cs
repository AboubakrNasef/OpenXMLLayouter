using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXMLLayouter.OpenXML_Tools.Visitors;



var _1WordDoc_Path = @"D:\Programming\0.Practice\OpenXML Trials\Word_Docs\1Word.docx";
var filePath = @"D:\Programming\0.Practice\OpenXML Trials\Word_Docs\splitleasing_erhvervsdel-AYoAiBMo.docx";

VisitFile(_1WordDoc_Path);

static void VisitFile(string filePath)
{
    using (WordprocessingDocument wordDocument =
        WordprocessingDocument.Open(filePath, false))
    {
        var layoutVisitor = new LayoutVisitor();
        wordDocument.Accept(layoutVisitor);

    }
}