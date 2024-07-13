using OpenXMLLayouter.Models.Graphics.Units;

namespace OpenXMLLayouter.Models.Graphics.Font
{
    public interface IFontMetrics
    {

        //
        // Summary:
        //     Gets the recommended distance above the baseline.
        //
        // Remarks:
        //     Will be <= 0.
        public PointUnit Ascent { get; set; }

        //
        // Summary:
        //     Gets the average character width.
        //
        // Remarks:
        //     Will be >= 0.
        public PointUnit AverageCharacterWidth { get; set; }

        //
        // Summary:
        //     Gets the greatest distance below the baseline for any glyph.
        //
        // Remarks:
        //     Will be >= 0.
        public PointUnit Bottom { get; set; }

        //
        // Summary:
        //     Gets the cap height.
        //
        // Remarks:
        //     Will be > 0, or 0 if cannot be determined.
        public PointUnit CapHeight { get; set; }

        //
        // Summary:
        //     Gets the recommended distance below the baseline.
        //
        // Remarks:
        //     Will be >= 0.
        public PointUnit Descent { get; set; }

        //
        // Summary:
        //     Gets the recommended distance to add between lines of text.
        //
        // Remarks:
        //     Will be >= 0.
        public PointUnit Leading { get; set; }
        //
        // Summary:
        //     Gets the max character width.
        //
        // Remarks:
        //     Will be >= 0.
        public PointUnit MaxCharacterWidth { get; set; }
        //
        // Summary:
        //     Gets the greatest distance above the baseline for any glyph.
        //
        // Remarks:
        //     Will be <= 0.
        public PointUnit Top { get; set; }

        //
        // Summary:
        //     Gets the height of an 'x' in px.
        //
        // Remarks:
        //     0 if no 'x' in face.
        public PointUnit XHeight { get; set; }

        //
        // Summary:
        //     Gets the maximum bounding box x value for all glyphs.
        public PointUnit XMax { get; set; }

        //
        // Summary:
        //     Gets the minimum bounding box x value for all glyphs.
        public PointUnit XMin { get; set; }
    }
}