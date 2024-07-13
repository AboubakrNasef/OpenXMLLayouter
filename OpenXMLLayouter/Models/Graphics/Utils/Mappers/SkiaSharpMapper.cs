using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Graphics.Utils.Mappers
{
    public static class SkiaSharpMapper
    {

        public static Size ToBounds(this SKRect value)
        {
var bounds = new Size()

            { BottomLeft=value.Location}

            return bounds;
        }
    }
}
