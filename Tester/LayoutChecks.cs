using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXMLLayouter.Models;
using OpenXMLLayouter.Models.Elements;
using OpenXMLLayouter.OpenXML_Tools.Visitors;

internal static class LayoutChecks
{
    public static void Run()
    {
        var checks = new (string Name, Action Check)[]
        {
            ("Text and paragraphs advance in points", Positions),
            ("Documents without styles are accepted", MissingStyles),
            ("Wrapped fragments preserve text and stay inside margins", Wrapping),
            ("Indentation and spacing use points", ParagraphFormatting),
            ("Run font formatting is retained", RunFormatting),
            ("Document defaults apply and reset between documents", DocumentDefaults),
            ("Empty paragraphs and explicit line breaks advance", EmptyParagraphsAndBreaks),
            ("Visitor reuse starts a fresh document", VisitorReuse),
            ("Unsupported tables are reported", UnsupportedTable),
            ("Invalid content widths are rejected", InvalidWidth),
        };
        foreach (var (name, check) in checks)
        {
            check();
            Console.WriteLine($"PASS: {name}");
        }
        Console.WriteLine($"{checks.Length} layout checks passed.");
    }

    private static void Positions()
    {
        var flow = Layout(true,
            new Paragraph(new Run(new Text("Hello ")), new Run(new Text("world"))),
            new Paragraph(new Run(new Text("Second"))),
            new SectionProperties(new PageMargin { Left = 1440, Top = 1440, Right = 1440, Bottom = 1440, Header = 0 }));
        var first = (ParagraphElement)flow.Children[0];
        var second = (ParagraphElement)flow.Children[1];
        Require(first.TopLeftPosition.X == 72 && first.TopLeftPosition.Y == 72,
            "A one-inch margin must place the first paragraph at (72, 72) points.");
        Require(first.Children[0].TopLeftPosition.X == 72, "Text must share the paragraph's left margin.");
        Require(first.Children[1].TopLeftPosition.X > first.Children[0].TopLeftPosition.X,
            "Successive runs must advance horizontally.");
        Require(second.TopLeftPosition.Y > first.TopLeftPosition.Y, "Successive paragraphs must advance vertically.");
        Require(first.Children.All(t => t.Parent == first), "Text must retain its composite parent.");
    }

    private static void MissingStyles()
    {
        var flow = Layout(false, new Paragraph(new Run(new Text("No styles part"))));
        Require(flow.Children.Count == 1, "A styles part is optional.");
    }

    private static void Wrapping()
    {
        const string value = "Hello world supercalifragilisticexpialidocious 🌍";
        var flow = Layout(false, new Paragraph(new Run(new Text(value))),
            new SectionProperties(new PageSize { Width = 3680 },
                new PageMargin { Left = 1440, Right = 1440, Top = 1440 }));
        var text = ((ParagraphElement)flow.Children.Single()).Children.Single();
        Require(string.Concat(text.Fragments.Select(f => f.Value)) == value, "Wrapping must preserve source text.");
        Require(text.Fragments.Select(f => f.TopLeftPosition.Y).Distinct().Count() > 1, "Narrow text must wrap.");
        Require(text.Fragments.All(f => f.TopLeftPosition.X >= 72 && f.TopLeftPosition.X + f.Width <= 112.001),
            "Fragments must fit inside the margins.");
        Require(text.Fragments.All(f => f.Parent == text && f.Baseline > f.TopLeftPosition.Y && f.Height > 0),
            "Fragments need parents and drawable baselines.");
    }

    private static void ParagraphFormatting()
    {
        var flow = Layout(false,
            new Paragraph(new ParagraphProperties(new Indentation { Left = "720", FirstLine = "360" },
                new SpacingBetweenLines { Before = "120", After = "240" }), new Run(new Text("First"))),
            new Paragraph(new Run(new Text("Second"))));
        var first = (ParagraphElement)flow.Children[0];
        var second = (ParagraphElement)flow.Children[1];
        Require(first.TopLeftPosition.X == 108 && first.TopLeftPosition.Y == 78, "Indent and space-before must use points.");
        Require(first.Children[0].Fragments[0].TopLeftPosition.X == 126, "First-line indent must apply to the first line.");
        Require(Math.Abs(second.TopLeftPosition.Y - first.TopLeftPosition.Y - first.Height - 12) < 0.001,
            "Space-after must separate paragraphs.");
    }

    private static void RunFormatting()
    {
        var flow = Layout(false, new Paragraph(new Run(new RunProperties(
            new RunFonts { Ascii = "Arial" }, new FontSize { Val = "36" }, new Bold(), new Italic()), new Text("Styled"))));
        var text = ((ParagraphElement)flow.Children.Single()).Children.Single();
        Require(text.FontFamily == "Arial" && text.FontSize == 18 && text.Bold && text.Italic,
            "Direct run formatting must be retained and half-points converted.");
    }

    private static void DocumentDefaults()
    {
        var visitor = new LayoutVisitor();
        using (var stream = new MemoryStream())
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var main = document.AddMainDocumentPart();
            main.Document = new Document(new Body(new Paragraph(new Run(new Text("Defaults")))));
            main.AddNewPart<StyleDefinitionsPart>().Styles = new Styles(new DocDefaults(
                new RunPropertiesDefault(new RunPropertiesBaseStyle(new FontSize { Val = "32" }, new Bold())),
                new ParagraphPropertiesDefault(new ParagraphPropertiesBaseStyle(new Indentation { Left = "720" }))));
            document.Accept(visitor);
            var paragraph = (ParagraphElement)visitor.FlowDoc.Children.Single();
            Require(paragraph.Children.Single().FontSize == 16 && paragraph.Children.Single().Bold,
                "Document run defaults must apply.");
            Require(paragraph.TopLeftPosition.X == 108, "Document paragraph defaults must apply.");
        }
        using var nextStream = new MemoryStream();
        using var next = WordprocessingDocument.Create(nextStream, WordprocessingDocumentType.Document);
        next.AddMainDocumentPart().Document = new Document(new Body(new Paragraph(new Run(new Text("Reset")))));
        next.Accept(visitor);
        var reset = (ParagraphElement)visitor.FlowDoc.Children.Single();
        Require(reset.Children.Single().FontSize == 11 && !reset.Children.Single().Bold && reset.TopLeftPosition.X == 72,
            "A document without defaults must not inherit the previous document's defaults.");
    }

    private static void EmptyParagraphsAndBreaks()
    {
        var flow = Layout(false, new Paragraph(),
            new Paragraph(new Run(new Text("Before"), new Break(), new Text("After"))));
        var empty = (ParagraphElement)flow.Children[0];
        var paragraph = (ParagraphElement)flow.Children[1];
        Require(empty.Height > 0 && paragraph.TopLeftPosition.Y > empty.TopLeftPosition.Y,
            "Empty paragraphs must occupy a line.");
        Require(paragraph.Children[2].TopLeftPosition.Y > paragraph.Children[0].TopLeftPosition.Y,
            "A line break must advance the next text to another line.");
    }

    private static void VisitorReuse()
    {
        var visitor = new LayoutVisitor();
        new Body(new Paragraph(new Run(new Text("First")))).Accept(visitor);
        new Body(new Paragraph(new Run(new Text("Second")))).Accept(visitor);
        Require(visitor.FlowDoc.Children.Count == 1
            && ((ParagraphElement)visitor.FlowDoc.Children[0]).Children.Single().Value == "Second",
            "Reusing a visitor must not append to its previous result.");
    }

    private static void UnsupportedTable()
    {
        try { Layout(false, new Table()); }
        catch (NotSupportedException) { return; }
        throw new InvalidOperationException("Unsupported tables must not silently flatten.");
    }

    private static void InvalidWidth()
    {
        try { Layout(false, new Paragraph(new Run(new Text("Text"))), new SectionProperties(new PageSize { Width = 100 })); }
        catch (InvalidDataException) { return; }
        throw new InvalidOperationException("Margins wider than the page must be rejected.");
    }

    internal static FlowDoc Layout(bool withStyles, params OpenXmlElement[] children)
    {
        using var stream = new MemoryStream();
        using var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document);
        var main = document.AddMainDocumentPart();
        main.Document = new Document(new Body(children));
        if (withStyles)
            main.AddNewPart<StyleDefinitionsPart>().Styles = new Styles(new DocDefaults());
        var visitor = new LayoutVisitor();
        document.Accept(visitor);
        return visitor.FlowDoc;
    }

    internal static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
