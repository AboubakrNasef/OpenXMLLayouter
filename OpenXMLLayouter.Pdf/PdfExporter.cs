using OpenXMLLayouter.Models;
using OpenXMLLayouter.Pdf.Visitors;
using PdfSharp.Pdf;

namespace OpenXMLLayouter.Pdf;

public static class PdfExporter
{
    /// <summary>Creates a PDF from an already arranged FlowDoc. The caller owns the result.</summary>
    public static PdfDocument Create(FlowDoc document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var pdf = new PdfDocument();
        try
        {
            using (var visitor = new PdfExportVisitor(pdf))
                document.Accept(visitor);
            return pdf;
        }
        catch
        {
            pdf.Dispose();
            throw;
        }
    }

    /// <summary>Saves a new PDF file. Existing files are never overwritten.</summary>
    public static void Save(FlowDoc document, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var pdf = Create(document);
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
        pdf.Save(stream, false);
    }
}
