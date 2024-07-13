using OpenXMLLayouter.Models.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Extensions
{
    public static class ELements_Extensions
    {
        public static bool IsSameParent(this FlowElement ele1, FlowElement ele2)
        {
            return ele1.Parent == ele2.Parent;
        }
    }
}
