using DocumentFormat.OpenXml.Office2013.PowerPoint;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Elements
{
    [DebuggerDisplay($"{{Value}}")]
    public class TextElement:FlowElement
    {
     
        public string Value { get; set; } = string.Empty;
        public string FontFamily { get; internal set; } = "Calibri";
        public double FontSize { get; internal set; } = 11;
        public bool Bold { get; internal set; }
        public bool Italic { get; internal set; }
        private readonly List<TextFragment> _fragments = new();
        public IReadOnlyList<TextFragment> Fragments => _fragments;

        public override void Accept(Visitors.IVisitor visitor)
        {
            ArgumentNullException.ThrowIfNull(visitor);
            visitor.Visit(this);
            foreach (var fragment in Fragments) fragment.Accept(visitor);
        }

        internal void ClearFragments() => _fragments.Clear();
        internal void AddFragment(TextFragment fragment)
        {
            fragment.Parent = this;
            _fragments.Add(fragment);
        }

    }
}
