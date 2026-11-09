
using OpenXMLLayouter.Models.Elements;

namespace OpenXMLLayouter.Models
{
    public class FlowDoc : FlowElement
    {
        public double PageWidth { get; internal set; } = 612;
        public double MarginLeft { get; internal set; } = 72;
        public double MarginRight { get; internal set; } = 72;
        public double MarginTop { get; internal set; } = 72;
        public double DefaultTabStop { get; internal set; } = 36;

        public override void Accept(Visitors.IVisitor visitor)
        {
            ArgumentNullException.ThrowIfNull(visitor);
            visitor.Visit(this);
            foreach (var child in Children) child.Accept(visitor);
        }

        private List<FlowElement> _children;

 
        public FlowDoc()
        {
            _children = new();
        }
        public IReadOnlyList<FlowElement> Children
        {
            get { return _children; }

        }

        public void Add(FlowElement flowElement)
        {
            if (flowElement.Parent is not null)
            {
                throw new InvalidOperationException("flow element already have parent");
            }
            flowElement.Parent = this;
            _children.Add(flowElement);
        }
    }
}
