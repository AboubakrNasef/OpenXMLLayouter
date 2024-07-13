using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Graphics.Units
{
    public struct PointUnit
    {
        public double Value { get; set; }

        public double Inch => Value / 72;
        public Twip Twip => Twip.FromInch(Inch);


        public PointUnit(double value)
        {
            Value = value;
        }

        #region Statics
        public static PointUnit FromInch(double inches)
        {
            var point = inches * 72;
            return new PointUnit(point);
        }
        #endregion
    }
}
