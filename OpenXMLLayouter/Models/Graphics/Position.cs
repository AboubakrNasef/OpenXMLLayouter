using OpenXMLLayouter.Models.Graphics.Units;
using System.Diagnostics;

namespace OpenXMLLayouter.Models.Graphics
{
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public struct Position
    {

        public Twip X;
        public Twip Y;
        public Position()
        {

        }

        public Position(Twip x, Twip y)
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
