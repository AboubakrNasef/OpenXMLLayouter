using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Visitors
{
    public interface IVisitable
    {
        void Accept(IVisitor visitor);

    }
}
