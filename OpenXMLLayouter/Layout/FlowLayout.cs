using System.Globalization;
using System.Text.RegularExpressions;
using OpenXMLLayouter.Models;
using OpenXMLLayouter.Models.Elements;
using SkiaSharp;

namespace OpenXMLLayouter.Layout;

/// <summary>Arranges a single section on a continuous canvas, in points (1/72 inch).</summary>
public static class FlowLayout
{
    public static void Arrange(FlowDoc document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var contentWidth = document.PageWidth - document.MarginLeft - document.MarginRight;
        if (!double.IsFinite(contentWidth) || contentWidth <= 0)
            throw new InvalidDataException("Page margins leave no room for text.");
        if (!double.IsFinite(document.DefaultTabStop) || document.DefaultTabStop <= 0)
            throw new InvalidDataException("The default tab interval must be finite and positive.");
        var y = document.MarginTop;
        foreach (var paragraph in document.Children.Cast<ParagraphElement>())
        {
            var left = document.MarginLeft + paragraph.LeftIndent;
            var right = document.PageWidth - document.MarginRight - paragraph.RightIndent;
            var firstLeft = left + paragraph.FirstLineIndent;
            if (right <= left || right <= firstLeft)
                throw new InvalidDataException("Paragraph indentation leaves no room for text.");
            y += paragraph.SpaceBefore;
            paragraph.TopLeftPosition = new Position(left, y);
            paragraph.Width = right - left;
            var lineLeft = firstLeft;
            var x = lineLeft;
            var ascent = 0.0;
            var descent = 0.0;
            var leading = 0.0;
            var line = new List<TextFragment>();

            void FinishLine()
            {
                var height = Math.Max(1, ascent + descent + leading) * paragraph.LineSpacing;
                foreach (var fragment in line)
                {
                    fragment.TopLeftPosition = new Position(fragment.TopLeftPosition.X, y);
                    fragment.Baseline = y + ascent;
                    fragment.Height = height;
                }
                y += height;
                line.Clear();
                ascent = descent = leading = 0;
                lineLeft = left;
                x = left;
            }

            foreach (var text in paragraph.Children)
            {
                text.ClearFragments();
                using var typeface = SKTypeface.FromFamilyName(text.FontFamily,
                    text.Bold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal,
                    SKFontStyleWidth.Normal,
                    text.Italic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright);
                using var paint = new SKPaint { Typeface = typeface, TextSize = (float)text.FontSize, IsAntialias = true };
                var metrics = paint.FontMetrics;

                void AddFragment(string value, double? advance = null)
                {
                    var width = advance ?? paint.MeasureText(value);
                    var fragment = new TextFragment
                    {
                        Value = value,
                        TopLeftPosition = new Position(x, y),
                        Width = width
                    };
                    text.AddFragment(fragment);
                    line.Add(fragment);
                    x += width;
                    ascent = Math.Max(ascent, -metrics.Ascent);
                    descent = Math.Max(descent, metrics.Descent);
                    leading = Math.Max(leading, metrics.Leading);
                }

                if (text.Value.Length == 0) AddFragment(string.Empty);
                // shortcut: wrapping measures each run independently; add shaping across runs for Word fidelity.
                foreach (Match match in Regex.Matches(text.Value, @"\r\n|\r|\n|\t|[^\S\r\n\t]+|[^\s]+"))
                {
                    var token = match.Value;
                    if (token is "\n" or "\r" or "\r\n")
                    {
                        AddFragment(string.Empty);
                        FinishLine();
                        AddFragment(string.Empty);
                        continue;
                    }
                    if (token == "\t")
                    {
                        var nextStop = document.MarginLeft
                            + (Math.Floor((x - document.MarginLeft) / document.DefaultTabStop) + 1) * document.DefaultTabStop;
                        foreach (var stop in paragraph.TabStops)
                        {
                            if (document.MarginLeft + stop <= x) continue;
                            nextStop = document.MarginLeft + stop;
                            break;
                        }
                        AddFragment("\t", Math.Max(0, Math.Min(nextStop, right) - x));
                        if (nextStop >= right)
                        {
                            FinishLine();
                            AddFragment(string.Empty);
                        }
                        continue;
                    }
                    var width = paint.MeasureText(token);
                    if (x > lineLeft && x + width > right) FinishLine();
                    if (x + width <= right)
                    {
                        AddFragment(token);
                        continue;
                    }

                    // Split an oversized word at text-element boundaries, preserving surrogate pairs and combining marks.
                    var characters = StringInfo.GetTextElementEnumerator(token);
                    var piece = string.Empty;
                    while (characters.MoveNext())
                    {
                        var character = characters.GetTextElement();
                        if (x + paint.MeasureText(piece + character) > right)
                        {
                            if (piece.Length > 0) AddFragment(piece);
                            if (x > lineLeft) FinishLine();
                            piece = string.Empty;
                            if (x + paint.MeasureText(character) > right)
                                throw new InvalidDataException("A text element is wider than the paragraph.");
                        }
                        piece += character;
                    }
                    if (piece.Length > 0) AddFragment(piece);
                }
            }
            FinishLine();
            paragraph.Height = y - paragraph.TopLeftPosition.Y;
            foreach (var text in paragraph.Children)
            {
                if (text.Fragments.Count == 0) continue;
                var minX = text.Fragments.Min(f => f.TopLeftPosition.X);
                var minY = text.Fragments.Min(f => f.TopLeftPosition.Y);
                text.TopLeftPosition = new Position(minX, minY);
                text.Width = text.Fragments.Max(f => f.TopLeftPosition.X + f.Width) - minX;
                text.Height = text.Fragments.Max(f => f.TopLeftPosition.Y + f.Height) - minY;
            }
            y += paragraph.SpaceAfter;
        }
        document.Width = document.PageWidth;
        document.Height = y;
    }
}
