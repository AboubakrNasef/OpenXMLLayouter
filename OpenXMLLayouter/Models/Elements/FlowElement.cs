
namespace OpenXMLLayouter.Models.Elements
{
    public abstract class FlowElement
    {
        public FlowElement? Parent { get; set; }
        public Position TopLeftPosition { get; set; }

        public void AdjustPosition(double topValue, double leftValue)
        {
            var left = TopLeftPosition.X + leftValue;
            var top = TopLeftPosition.Y + topValue;

            TopLeftPosition = new Position(left,top);
        }
    }
}
