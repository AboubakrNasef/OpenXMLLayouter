using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Elements
{
    public class ParagraphElement : FlowElement
    {
        private List<TextElement> _children;




        public ParagraphElement()
        {
            _children = new();
        }
        public IReadOnlyList<TextElement> Children
        {
            get { return _children; }

        }
        public void Add(TextElement textElement)
        {
            if (textElement.Parent is not null)
            {
                throw new InvalidOperationException("text element already have parent ");
            }
            textElement.Parent = this;
            _children.Add(textElement);
        }


    }
}
