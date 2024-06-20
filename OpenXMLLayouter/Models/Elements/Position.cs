using System.Diagnostics;

namespace OpenXMLLayouter.Models.Elements
{
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public  struct Position
    {

        public double X;
        public double Y;
        public Position()
        {
            
        }

        public Position(double x, double y)
        {
            X = x;
            Y = y;
        }

        private string GetDebuggerDisplay()
        {
            return $"{X},{Y}";
        }
    }
}
