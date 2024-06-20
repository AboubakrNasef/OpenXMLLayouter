using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenXMLLayouter.Utils
{
    public static class OpenXML_Utils
    {
        public static double TwipToINCH(double value)
        {      
              return value /  OpenXMLConstants.TWIPS_OF_INCH;
        }
        public static double TwipToINCH(uint value)
        {
            return (double)(value / OpenXMLConstants.TWIPS_OF_INCH);
        }
        public static double TwipToINCH(StringValue stringValue)
        {
            var value = StringValueToDouble(stringValue);

            return TwipToINCH(value);
        }
        public static double StringValueToDouble(StringValue stringValue)
        {
            stringValue.Value = stringValue;
            var result = double.TryParse(stringValue, out var value);
            if (result)
            {
                return value ;
            }

            return 0;
        }
        public static double GetPageMarginLeftAsInch(PageMargin pageMargin)
        {
           
            if (pageMargin.Left.HasValue)
            {
                return TwipToINCH(pageMargin.Left.Value);
            }
            return 0;
        }
        public static double GetPageMarginTopAsInch(PageMargin pageMargin)
        {
            var result = 0.0;
            if (pageMargin.Top.HasValue)
            {
                result+= TwipToINCH(pageMargin.Top.Value);
            }
            if (pageMargin.Header.HasValue)
            {
                result += TwipToINCH(pageMargin.Header.Value);
            }
            return result;
        }


 

    }
}
