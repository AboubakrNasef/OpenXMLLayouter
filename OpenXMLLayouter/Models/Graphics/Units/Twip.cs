using DocumentFormat.OpenXml.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Models.Graphics.Units
{
    public struct Twip
    {
        public int Value { get; set; }

        public double Inch => Value / 1440;
        public PointUnit PointUnit => PointUnit.FromInch(Inch);

        public Twip(int value)
        {
            Value = value;
        }


        #region Operators
        public static Twip operator + (Twip a, Twip b) => new Twip(a.Value + b.Value);
        public static Twip operator - (Twip a, Twip b) => new Twip(a.Value - b.Value);
        public static Twip operator * (Twip a, Twip b) => new Twip(a.Value * b.Value);
        public static Twip operator / (Twip a, Twip b) => new Twip(a.Value / b.Value);
        #endregion

        #region Statics

        public static Twip FromInch(double inches)
        {
            var twip = (int)inches * 1440;
            return new Twip(twip);
        }
        #endregion
    }
}
