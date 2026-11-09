namespace OpenXMLLayouter.Models.Elements
{
    public abstract class FlowElement : Visitors.IVisitable
    {
        public FlowElement? Parent { get; set; }
        public Position TopLeftPosition { get; set; }
        public double Width { get; internal set; }
        public double Height { get; internal set; }

        public virtual void Accept(Visitors.IVisitor visitor)
        {
            ArgumentNullException.ThrowIfNull(visitor);
            visitor.Visit(this);
        }

        public void AdjustPosition(double topValue, double leftValue)
        {
            var left = TopLeftPosition.X + leftValue;
            var top = TopLeftPosition.Y + topValue;

            TopLeftPosition = new Position(left,top);
        }
    }
}
