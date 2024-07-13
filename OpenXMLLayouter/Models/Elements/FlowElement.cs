using OpenXMLLayouter.Models.Graphics;
using OpenXMLLayouter.Models.Graphics.Units;

namespace OpenXMLLayouter.Models.Elements
{
    public abstract class FlowElement
    {
        public FlowElement? Parent { get; set; }
        public Position TopLeftPosition { get; set; }

        public void AdjustPosition(Twip topValue, Twip leftValue)
        {
            var left = TopLeftPosition.X + leftValue;
            var top = TopLeftPosition.Y + topValue;

            TopLeftPosition = new Position(left,top);
        }
    }
}
