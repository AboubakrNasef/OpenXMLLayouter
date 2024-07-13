using OpenXMLLayouter.Models.Graphics.Font;
using OpenXMLLayouter.Models.Graphics.Units;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Graphics.Utils.Mappers
{
    public static class FontMetricsMapper
    {
        public static IFontMetrics FromSkiaFontMetrics(SKFontMetrics sKFontMetrics,double fontSize)
        {
            return new FontMetrics()
            {
                Ascent = new PointUnit(sKFontMetrics.Ascent),
                Descent = new PointUnit(sKFontMetrics.Descent),
                XHeight = new PointUnit(sKFontMetrics.XHeight),
                XMax = new PointUnit(sKFontMetrics.XMax),
                XMin = new PointUnit(sKFontMetrics.XMin),
                MaxCharacterWidth = new PointUnit(sKFontMetrics.MaxCharacterWidth),
                AverageCharacterWidth  = new PointUnit(sKFontMetrics.AverageCharacterWidth),
                Bottom = new PointUnit(sKFontMetrics.Bottom),
                Top = new PointUnit(sKFontMetrics.Top),
                CapHeight = new PointUnit(sKFontMetrics.CapHeight),
                Leading = new PointUnit(sKFontMetrics.Leading),
            };
        }

    }
}
