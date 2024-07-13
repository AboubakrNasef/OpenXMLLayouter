
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Dumpify;
using OpenXMLLayouter.OpenXML_Tools.Visitors;
using SkiaSharp;




var _1WordDoc_Path = @"D:\Programming\0.Practice\OpenXML Trials\Word_Docs\1Word.docx";
var filePath = @"D:\Programming\0.Practice\OpenXML Trials\Word_Docs\splitleasing_erhvervsdel-AYoAiBMo.docx";


// Create a paint object
using (var paint = new SKPaint())
{
    paint.TextSize = 100; // Set the text size
    paint.IsAntialias = true; // Enable antialiasing
    paint.Color = SKColors.Black; // Set the text color
    paint.Typeface = SKTypeface.FromFamilyName("Arial"); // Set the typeface to Arial

    // Define the text
    string text = "Hello";

    // Measure the text bounds
    SKRect textBounds = new SKRect();
    float textWidth = paint.MeasureText(text, ref textBounds);

    // Get font metrics
    SKFontMetrics metrics;
    paint.GetFontMetrics(out metrics);

    // Calculate the height including ascent and descent
    float textHeight = metrics.Descent - metrics.Ascent;

    // Output the text bounds including ascent and descent
    Console.WriteLine($"Text Bounds: {textBounds}");
    Console.WriteLine($"Left: {textBounds.Left}");
    Console.WriteLine($"Top: {metrics.Ascent}");
    Console.WriteLine($"Right: {textBounds.Right}");
    Console.WriteLine($"Bottom: {metrics.Descent}");
    Console.WriteLine($"Width: {textBounds.Width}");
    Console.WriteLine($"Height: {textHeight}");

}
    //VisitFile(_1WordDoc_Path);

    static void VisitFile(string filePath)
{
    using (WordprocessingDocument wordDocument =
        WordprocessingDocument.Open(filePath, false))
    {

        var layoutVisitor = new LayoutVisitor();
        wordDocument.Accept(layoutVisitor);

    }
}