using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXMLLayouter.Models;
using OpenXMLLayouter.Models.Elements;
using OpenXMLLayouter.Pdf;
using OpenXMLLayouter.Pdf.Fonts;
using OpenXMLLayouter.Pdf.Visitors;
using OpenXMLLayouter.Visitors;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using SkiaSharp;

internal static class PdfChecks
{
    public static void Run()
    {
        var checks = new (string Name, Action Check)[]
        {
            ("Font resolver supplies readable fonts for all style requests", FontResolution),
            ("Missing font families use the layout fallback", MissingFont),
            ("Model visitor walks every element in order", Traversal),
            ("PDF contains positioned text and preserves its page width", PdfContent),
            ("Continuous content is not cut off at Letter height", TallContent),
            ("Unarranged text is rejected", UnarrangedText),
            ("PDF save preserves an existing file", ExistingFile),
            ("PDF visitors cannot be used after disposal", DisposedVisitor),
        };
        foreach (var (name, check) in checks)
        {
            check();
            Console.WriteLine($"PASS: {name}");
        }
        Console.WriteLine($"{checks.Length} PDF checks passed.");
    }

    private static FlowDoc Sample() => LayoutChecks.Layout(false,
        new Paragraph(new Run(new RunProperties(new RunFonts { Ascii = "Arial" }), new Text("First"))),
        new Paragraph(new Run(new RunProperties(new RunFonts { Ascii = "Arial" }, new Bold()), new Text("Second"))),
        new SectionProperties(new PageSize { Width = 11906 }));

    private static void FontResolution()
    {
        var resolver = new SkiaFontResolver();
        foreach (var (bold, italic) in new[] { (false, false), (true, false), (false, true), (true, true) })
        {
            var info = resolver.ResolveTypeface("DejaVu Sans", bold, italic);
            var bytes = resolver.GetFont(info.FaceName);
            using var data = SKData.CreateCopy(bytes);
            using var face = SKTypeface.FromData(data);
            LayoutChecks.Require(face is not null, "The resolver must return a valid font file for each style.");
            using var selected = SKTypeface.FromFamilyName("DejaVu Sans",
                bold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal, SKFontStyleWidth.Normal,
                italic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright);
            LayoutChecks.Require(face!.FamilyName == selected.FamilyName,
                "PDF font selection must match the layout engine's font selection.");
        }
    }

    private static void MissingFont()
    {
        const string missingFamily = "OpenXMLLayouter-Nonexistent-Font-179B4C";
        var resolver = new SkiaFontResolver();
        var info = resolver.ResolveTypeface(missingFamily, false, false);
        using var data = SKData.CreateCopy(resolver.GetFont(info.FaceName));
        using var face = SKTypeface.FromData(data);
        using var expected = SKTypeface.FromFamilyName(missingFamily) ?? SKTypeface.FromFamilyName(null);
        LayoutChecks.Require(face is not null && expected is not null && face.FamilyName == expected.FamilyName,
            "An unavailable family must resolve to the same fallback font used for measurement.");
    }

    private static void Traversal()
    {
        var visitor = new RecordingVisitor();
        Sample().Accept(visitor);
        LayoutChecks.Require(visitor.Visits.SequenceEqual(new[]
        {
            "document", "paragraph", "text", "fragment", "paragraph", "text", "fragment"
        }), "Typed visitors must visit the parent before each child, including fragments.");
    }

    private static void PdfContent()
    {
        var flow = Sample();
        var positions = flow.Children.OfType<ParagraphElement>().SelectMany(p => p.Children)
            .SelectMany(t => t.Fragments).Select(f => (f.TopLeftPosition, f.Baseline)).ToArray();
        using var pdf = PdfExporter.Create(flow);
        using var stream = new MemoryStream();
        pdf.Save(stream, false);
        stream.Position = 0;
        using var reopened = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
        LayoutChecks.Require(reopened.PageCount == 1, "A continuous FlowDoc must create one PDF page.");
        var page = reopened.Pages[0];
        LayoutChecks.Require(Math.Abs(page.Width.Point - 595.3) < 0.01, "PDF page width must match the section width.");
        var content = Encoding.ASCII.GetString(page.Contents.CreateSingleContent().Stream!.UnfilteredValue);
        LayoutChecks.Require(Regex.Matches(content, @"\b(?:Tj|TJ)\b").Count >= 2,
            "Both paragraphs must produce real PDF text drawing operations.");
        LayoutChecks.Require(positions.SequenceEqual(flow.Children.OfType<ParagraphElement>().SelectMany(p => p.Children)
            .SelectMany(t => t.Fragments).Select(f => (f.TopLeftPosition, f.Baseline))),
            "PDF export must not mutate the layout.");
    }

    private static void TallContent()
    {
        var flow = LayoutChecks.Layout(false, Enumerable.Range(0, 100)
            .Select(_ => new Paragraph(new Run(new Text("Line")))).ToArray());
        using var pdf = PdfExporter.Create(flow);
        LayoutChecks.Require(pdf.Pages[0].Height.Point >= flow.Height && pdf.Pages[0].Height.Point > 792,
            "The PDF page must include all the continuous layout content.");
    }

    private static void UnarrangedText()
    {
        var flow = new FlowDoc();
        var paragraph = new ParagraphElement();
        paragraph.Add(new TextElement { Value = "Not measured" });
        flow.Add(paragraph);
        try { using var pdf = PdfExporter.Create(flow); }
        catch (InvalidOperationException) { return; }
        throw new InvalidOperationException("Unarranged text must not silently produce an empty PDF.");
    }

    private static void ExistingFile()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "keep this file");
            try
            {
                PdfExporter.Save(new FlowDoc(), path);
                throw new InvalidOperationException("Saving over an existing file must fail.");
            }
            catch (IOException)
            {
                LayoutChecks.Require(File.ReadAllText(path) == "keep this file", "Existing files must be preserved.");
            }
        }
        finally { File.Delete(path); }
    }

    private static void DisposedVisitor()
    {
        using var pdf = new PdfDocument();
        var visitor = new PdfExportVisitor(pdf);
        visitor.Dispose();
        try { new FlowDoc().Accept(visitor); }
        catch (ObjectDisposedException) { return; }
        throw new InvalidOperationException("A disposed visitor must reject traversal.");
    }

    private sealed class RecordingVisitor : IVisitor
    {
        public List<string> Visits { get; } = new();
        public void Visit(IVisitable element) => throw new InvalidOperationException("Typed dispatch was skipped.");
        public void Visit(FlowDoc document) => Visits.Add("document");
        public void Visit(ParagraphElement paragraph) => Visits.Add("paragraph");
        public void Visit(TextElement text) => Visits.Add("text");
        public void Visit(TextFragment fragment) => Visits.Add("fragment");
    }
}
