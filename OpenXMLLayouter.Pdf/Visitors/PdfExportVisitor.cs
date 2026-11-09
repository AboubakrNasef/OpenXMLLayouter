using OpenXMLLayouter.Models;
using OpenXMLLayouter.Models.Elements;
using OpenXMLLayouter.Pdf.Fonts;
using OpenXMLLayouter.Visitors;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace OpenXMLLayouter.Pdf.Visitors;

/// <summary>Draws an already arranged FlowDoc. Dispose before saving the PDF.</summary>
public sealed class PdfExportVisitor : IVisitor, IDisposable
{
    private readonly PdfDocument _pdf;
    private XGraphics? _graphics;
    private XFont? _font;
    private TextElement? _text;
    private bool _disposed;

    public PdfExportVisitor(PdfDocument pdf)
    {
        ArgumentNullException.ThrowIfNull(pdf);
        SkiaFontResolver.EnsureConfigured();
        _pdf = pdf;
    }

    public void Visit(FlowDoc document)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_graphics is not null)
            throw new InvalidOperationException("Use a new PDF visitor for each FlowDoc.");
        if (!double.IsFinite(document.Height) || document.Height < 0
            || !double.IsFinite(document.MarginTop) || document.MarginTop < 0)
            throw new InvalidDataException("Document height and top margin must be finite and nonnegative.");

        // shortcut: FlowDoc has no pages; preserve its continuous canvas until pagination exists in the layout model.
        var height = Math.Max(792, document.Height + document.MarginTop);
        if (!double.IsFinite(document.PageWidth) || document.PageWidth <= 0
            || document.PageWidth > 14400 || height > 14400)
            throw new NotSupportedException("The continuous PDF page must fit within 14,400 points per side.");
        var page = _pdf.AddPage();
        page.Width = XUnit.FromPoint(document.PageWidth);
        page.Height = XUnit.FromPoint(height);
        _graphics = XGraphics.FromPdfPage(page);
    }

    public void Visit(ParagraphElement paragraph) { }

    public void Visit(TextElement text)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_graphics is null)
            throw new InvalidOperationException("Visit a FlowDoc before its text.");
        if (text.Fragments.Count == 0 && text.Value.Length > 0)
            throw new InvalidOperationException("Arrange the FlowDoc before exporting its text.");
        _text = text;
        var style = XFontStyleEx.Regular;
        if (text.Bold) style |= XFontStyleEx.Bold;
        if (text.Italic) style |= XFontStyleEx.Italic;
        _font = new XFont(text.FontFamily, text.FontSize, style);
    }

    public void Visit(TextFragment fragment)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_graphics is null || _font is null || _text is null || fragment.Parent != _text)
            throw new InvalidOperationException("Visit fragments through their owning FlowDoc.");
        if (!double.IsFinite(fragment.TopLeftPosition.X) || !double.IsFinite(fragment.Baseline))
            throw new InvalidDataException("Text positions must be finite.");
        if (fragment.Value.Length == 0 || fragment.Value == "\t") return;
        _graphics.DrawString(fragment.Value, _font, XBrushes.Black,
            new XPoint(fragment.TopLeftPosition.X, fragment.Baseline), XStringFormats.BaseLineLeft);
    }

    public void Visit(IVisitable element) =>
        throw new NotSupportedException($"PDF export for {element.GetType().Name} is not supported.");

    public void Dispose()
    {
        if (_disposed) return;
        _graphics?.Dispose();
        _disposed = true;
    }
}
