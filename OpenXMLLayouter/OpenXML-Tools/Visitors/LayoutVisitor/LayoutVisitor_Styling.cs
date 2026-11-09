using DocumentFormat.OpenXml.Wordprocessing;
using System.Globalization;

namespace OpenXMLLayouter.OpenXML_Tools.Visitors;

public partial class LayoutVisitor
{
    private static double Twips(string value) => double.Parse(value, CultureInfo.InvariantCulture) / 20;

    public void Visit(Indentation indentation)
    {
        if (currentParagraphElement is not { } paragraph) return;
        if (indentation.Left?.Value is { } left) paragraph.LeftIndent = Twips(left);
        if (indentation.Right?.Value is { } right) paragraph.RightIndent = Twips(right);
        if (indentation.FirstLine?.Value is { } first) paragraph.FirstLineIndent = Twips(first);
        if (indentation.Hanging?.Value is { } hanging) paragraph.FirstLineIndent = -Twips(hanging);
    }
    public void Visit(SpacingBetweenLines spacing)
    {
        if (currentParagraphElement is not { } paragraph) return;
        if (spacing.Before?.Value is { } before) paragraph.SpaceBefore = Twips(before);
        if (spacing.After?.Value is { } after) paragraph.SpaceAfter = Twips(after);
        if (spacing.Line?.Value is { } line)
        {
            if (spacing.LineRule is not null && spacing.LineRule.Value != LineSpacingRuleValues.Auto)
                throw new NotSupportedException("Only automatic line spacing is supported.");
            paragraph.LineSpacing = double.Parse(line, CultureInfo.InvariantCulture) / 240;
            if (paragraph.LineSpacing < 1 || !double.IsFinite(paragraph.LineSpacing))
                throw new NotSupportedException("Line spacing must be at least single spaced.");
        }
    }
    public void Leave(Indentation indentation) { }
    public void Leave(SpacingBetweenLines spacing) { }
}
