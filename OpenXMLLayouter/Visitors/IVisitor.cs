using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Visitors
{
    public interface IVisitor
    {
        void Visit(IVisitable visitor);
        void Visit(Models.FlowDoc document) => Visit((IVisitable)document);
        void Visit(Models.Elements.ParagraphElement paragraph) => Visit((IVisitable)paragraph);
        void Visit(Models.Elements.TextElement text) => Visit((IVisitable)text);
        void Visit(Models.Elements.TextFragment fragment) => Visit((IVisitable)fragment);
    }
}
