namespace OpenXMLLayouter.Models.Elements;

/// <summary>A measured piece of text on one line. Coordinates and sizes are in points.</summary>
public sealed class TextFragment : FlowElement
{
    public string Value { get; internal set; } = string.Empty;
    public double Baseline { get; internal set; }

    public override void Accept(Visitors.IVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        visitor.Visit(this);
    }
}
