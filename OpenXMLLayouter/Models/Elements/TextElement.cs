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
     
        public string Value { get; set; }

    }
}
