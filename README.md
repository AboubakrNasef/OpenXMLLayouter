# OpenXMLLayouter

For the specification catalogs and a step-by-step implementation order, start
with the [Word OpenXML reference](docs/openxml/README.md) and its
[implementation roadmap](docs/openxml/IMPLEMENTATION-ROADMAP.md).

Builds a composite representation of a Word document, then measures and positions
its paragraphs and text. `LayoutVisitor` collects the model during traversal;
`FlowLayout.Arrange` runs when the visitor leaves the body.

```csharp
using DocumentFormat.OpenXml.Packaging;
using OpenXMLLayouter.Models.Elements;
using OpenXMLLayouter.OpenXML_Tools.Visitors;

using var document = WordprocessingDocument.Open("example.docx", false);
var visitor = new LayoutVisitor();
document.Accept(visitor);
var flowDocument = visitor.FlowDoc;

foreach (var paragraph in flowDocument.Children.OfType<ParagraphElement>())
    foreach (var text in paragraph.Children)
        foreach (var fragment in text.Fragments)
        {
            // Draw fragment.Value using text.FontFamily, FontSize, Bold and Italic,
            // at fragment.TopLeftPosition.X and fragment.Baseline.
        }
```

All positions and sizes use **points (72 points = 1 inch)** and are absolute within
one continuous canvas. The origin is the top-left of the document. There is no
pagination in this version. Page width and top/left/right margins come from the
section, defaulting to US Letter width and one-inch margins when omitted.

The tree is `FlowDoc -> ParagraphElement -> TextElement -> TextFragment`. Source
text is retained in `TextElement.Value`; each fragment is a measured piece on one
line. `TopLeftPosition`, `Width`, and `Height` describe layout boxes rather than
ink bounds. A text element spanning lines has a bounding box enclosing its
fragments; use the fragments to draw it. Mixed font sizes share a line baseline.

Supported: direct run font family/size/bold/italic, document defaults, paragraph
left/right/first-line/hanging indents, before/after spacing, automatic line-spacing
multiples of at least one, empty paragraphs, explicit text line breaks, tabs, and
basic word wrapping. Tabs advance to custom left-aligned stops or, after the last
custom stop, to the next automatic stop on the left-margin grid. The automatic
interval is read from document settings and defaults to 36 points (half an inch).
Tab stops use points in the model; OpenXML twips are converted during parsing.
Consecutive tabs advance individually; a stop at or beyond the right edge consumes
the rest of the line and moves following text to the next line. Tab fragments
retain `Value = "\t"` and the measured gap width; PDF export skips drawing their
glyphs. Custom stops can be cleared, including stops inherited from document
defaults. Long words split at Unicode text-element boundaries. Text is
measured with SkiaSharp, using installed fonts; unavailable fonts fall back.

This is an approximate layout, not a Word-compatible typesetting engine. Named
styles, theme fonts, numbering, alignment, bidirectional/complex-script shaping,
headers/footers, and Word's paragraph-spacing rules are not resolved. Wrapping
measures runs independently, so words split across runs can wrap differently from
Word. Center/right/decimal tabs and tab leaders are not supported. Tables,
multiple sections/columns, drawings, and page/column
breaks throw `NotSupportedException` rather than supplying misleading positions.

The library references SkiaSharp and its matching Linux native-assets package.
Linux deployment also requires fontconfig and installed fonts; see the PDF export
setup below.

Tester accepts a path and prints positioned fragments:

```text
dotnet run --project Tester -- example.docx
dotnet run --project Tester -- --self-test
```

The self-checks exercise margins, cursor advancement, wrapping, paragraph/run
formatting, breaks, visitor reuse, optional styles, and unsupported/invalid input.

## PDF export

`OpenXMLLayouter.Pdf` takes an already arranged `FlowDoc` and draws it using
the cross-platform PDFsharp 6.2.4 package. The PDF project and Tester target
`net10.0`; the layout library remains `net8.0`. No Windows target or GDI dependency
is required. `SkiaFontResolver` supplies font data using the same SkiaSharp font
selection as layout (see the
[PDFsharp font-resolver documentation](https://docs.pdfsharp.net/PDFsharp/Topics/Fonts/Font-Resolving.html)).

On Debian/Ubuntu, install fontconfig and a basic TrueType font family in the
runtime environment or container image:

```sh
apt-get update && apt-get install -y --no-install-recommends libfontconfig1 fonts-dejavu-core
```

SkiaSharp's Linux native assets are included through the layout library. Install
any other fonts used by your documents to preserve their intended appearance;
unavailable font families use SkiaSharp's installed fallback. Standalone TrueType
fonts are supported; font collections require extraction and are rejected with an
explicit error by this resolver.

The exporter registers `SkiaFontResolver` before creating fonts, unless the host
already registered another PDFsharp font resolver. PDFsharp font configuration is
process-wide: hosts that use PDFsharp elsewhere should set
`GlobalFontSettings.FontResolver = new SkiaFontResolver()` once at startup, before
any `XFont` is created. Do not replace the resolver between requests.

```csharp
using OpenXMLLayouter.Pdf;

PdfExporter.Save(flowDocument, "output.pdf");
```

`Save` creates a new file and refuses to overwrite an existing one. Alternatively,
`PdfExporter.Create(flowDocument)` returns a `PdfDocument` that you own and can
save to a stream or customize before saving.

The model implements `IVisitable`. Its `Accept` methods walk the tree in order:
document, paragraphs, text elements, then fragments. `IVisitor` provides typed
overloads for each model type; existing generic visitors still receive visits
through `Visit(IVisitable)`. `PdfExportVisitor` creates the page at the document,
selects the font at each text element, and draws each fragment at its stored X
coordinate and baseline, without recalculating or mutating the layout.

You can also use the visitor directly:

```csharp
using OpenXMLLayouter.Pdf.Visitors;
using PdfSharp.Pdf;

using var pdf = new PdfDocument();
using (var visitor = new PdfExportVisitor(pdf))
    flowDocument.Accept(visitor);
pdf.Save("output.pdf"); // Dispose the visitor before saving; the caller owns pdf.
```

The current model has no pages. Export therefore produces **one continuous PDF
page**, at least 792 points high, extended to fit the document plus a trailing
margin equal to `MarginTop`. Dimensions exceeding 14,400 points are rejected.
Text is black and retains family, size, bold, and italic. Font fallback or metric
differences between SkiaSharp and PDFsharp can change glyph appearance or widths;
using the same installed fonts reduces those differences. The layout limitations
above still apply, including the lack of complex-script shaping.

Tester keeps `Hello.docx` as its no-argument default. Supply two paths to export:

```text
dotnet run --project Tester -- input.docx output.pdf
dotnet run --project Tester -- --self-test
```

Self-checks also cover model traversal, PDF text content and page dimensions,
tall content, unarranged text, existing-file protection, and disposed visitors.
These checks have been added but not run, at the user's request.
