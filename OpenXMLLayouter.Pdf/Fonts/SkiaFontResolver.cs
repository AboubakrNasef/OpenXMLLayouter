using System.Collections.Concurrent;
using PdfSharp.Fonts;
using SkiaSharp;

namespace OpenXMLLayouter.Pdf.Fonts;

/// <summary>Supplies PDFsharp with fonts selected by the same engine used for layout.</summary>
public sealed class SkiaFontResolver : IFontResolver
{
    private static readonly object ConfigurationLock = new();
    private readonly ConcurrentDictionary<string, byte[]> _fonts = new();

    internal static void EnsureConfigured()
    {
        lock (ConfigurationLock)
        {
            // PDFsharp font configuration is process-wide and must precede the first XFont.
            GlobalFontSettings.FontResolver ??= new SkiaFontResolver();
        }
    }

    public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(familyName);
        var faceName = $"{familyName}|{bold}|{italic}";
        _fonts.GetOrAdd(faceName, _ => ReadFont(familyName, bold, italic));
        return new FontResolverInfo(faceName);
    }

    public byte[] GetFont(string faceName) => _fonts[faceName];

    private static byte[] ReadFont(string familyName, bool bold, bool italic)
    {
        using var typeface = SKTypeface.FromFamilyName(familyName,
            bold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal,
            SKFontStyleWidth.Normal,
            italic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright)
            ?? SKTypeface.FromFamilyName(null)
            ?? throw new InvalidOperationException($"No font is available for '{familyName}'. Install fonts on the host.");
        using var stream = typeface.OpenStream()
            ?? throw new InvalidOperationException($"Cannot read font data for '{familyName}'.");
        var bytes = new byte[stream.Length];
        if (bytes.Length == 0 || stream.Read(bytes, bytes.Length) != bytes.Length)
            throw new InvalidDataException($"Incomplete font data for '{familyName}'.");
        // shortcut: collections need face extraction; use standalone TrueType fonts until collection support is added.
        if (bytes.Length >= 4 && bytes[0] == 't' && bytes[1] == 't' && bytes[2] == 'c' && bytes[3] == 'f')
            throw new NotSupportedException($"'{familyName}' is a font collection. Install a standalone TrueType font instead.");
        return bytes;
    }
}
