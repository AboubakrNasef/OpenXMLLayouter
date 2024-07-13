
using OpenXMLLayouter.Models.Graphics.Units;


namespace OpenXMLLayouter.Models.Graphics.Font
{
    public class FontMetrics : IFontMetrics
    {
        public PointUnit FontSize { get; set; }
        public PointUnit Ascent { get; set; }   
        public PointUnit AverageCharacterWidth { get; set; }
        public PointUnit Bottom { get; set; }
        public PointUnit CapHeight { get; set; }
        public PointUnit Descent { get; set; }
        public PointUnit Leading { get; set; }
        public PointUnit MaxCharacterWidth { get; set; }
        public PointUnit Top { get; set; }
        public PointUnit XHeight { get; set; }
        public PointUnit XMax { get; set; }
        public PointUnit XMin { get; set; }
    }
}
