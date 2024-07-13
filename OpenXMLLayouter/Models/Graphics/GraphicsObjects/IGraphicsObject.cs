using OpenXMLLayouter.Models.Graphics.Units;

namespace OpenXMLLayouter.Models.Graphics.GraphicsObjects
{
    public interface IGraphicsObject
    {
        Size GetTextBounds(string text, Twip fontSize);

    }
}
