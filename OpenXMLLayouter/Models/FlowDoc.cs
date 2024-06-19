
using OpenXMLLayouter.Models.Elements;

namespace OpenXMLLayouter.Models
{
    public class FlowDoc
    {

        public List<FlowElement> Children { get; set; }

        public FlowDoc(List<FlowElement> children)
        {
            Children = children;
        }
    }
}
