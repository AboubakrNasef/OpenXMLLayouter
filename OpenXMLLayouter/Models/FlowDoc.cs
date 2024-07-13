
using OpenXMLLayouter.Models.Elements;

namespace OpenXMLLayouter.Models
{
    public class FlowDoc : FlowElement
    {

        private List<FlowElement> _children;

 
        public FlowDoc()
        {
            _children = new();
        }
        public IReadOnlyList<FlowElement> Childrens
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
