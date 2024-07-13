using OpenXMLLayouter.Models.Graphics.Units;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Graphics.GraphicsObjects
{
    public class SkiaSharpGraphicsObject : IGraphicsObject
    {
        private readonly SKPaint sKPaint;


        public SkiaSharpGraphicsObject(SKPaint sKPaint)
        {
            this.sKPaint = sKPaint;
        }

        public Size GetTextBounds(string text, Twip fontSize, string fontFamily)
        {
            using (var paint = new SKPaint())
            {
                SKTypeface typeFace =  SKTypeface.FromFamilyName(fontFamily);
                var skFont = new SKFont(typeFace, ((float)fontSize.PointUnit.Value));

                // Measure the text bounds
                skFont.MeasureText(text,out var textBounds);
           

            }
        }
    }
}
