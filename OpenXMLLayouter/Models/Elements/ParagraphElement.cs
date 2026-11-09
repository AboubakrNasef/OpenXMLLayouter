using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Elements
{
    public class ParagraphElement : FlowElement
    {
        public double LeftIndent { get; internal set; }
        public double RightIndent { get; internal set; }
        public double FirstLineIndent { get; internal set; }
        public double SpaceBefore { get; internal set; }
        public double SpaceAfter { get; internal set; }
        public double LineSpacing { get; internal set; } = 1;
        internal SortedSet<double> CustomTabStops { get; } = new();
        public IReadOnlyCollection<double> TabStops => CustomTabStops;

        public override void Accept(Visitors.IVisitor visitor)
        {
            ArgumentNullException.ThrowIfNull(visitor);
            visitor.Visit(this);
            foreach (var child in Children) child.Accept(visitor);
        }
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
