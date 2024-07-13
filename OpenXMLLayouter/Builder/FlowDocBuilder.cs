using OpenXMLLayouter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Builder
{
    public class FlowDocBuilder
    {

        public  string FilePath { get; private set; }
        private FlowDoc _flowDoc;
        public FlowDocBuilder(string filePath)
        {
            FilePath = filePath;
            _flowDoc = new FlowDoc();
        }





        public FlowDoc Build()
        {

           


            return _flowDoc;
        }
    }
}
