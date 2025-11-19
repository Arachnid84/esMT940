/*
 * MIT License
 * 
 * Copyright (c) 2025 Extreme Solutions
 * 
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 * 
 * The above copyright notice and this permission notice shall be included in all
 * copies or substantial portions of the Software.
 * 
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
 * SOFTWARE.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esMT940
{
    internal class Utility
    {
        public static CultureInfo CInfo = new CultureInfo("en-US");

        public static DateTime ParseDate(string year, string month, string day, CultureInfo cultureInfo)
        {
            if (string.IsNullOrWhiteSpace(year))
            {
                throw new ArgumentException("year can not be empty", nameof(year));
            }

            if (string.IsNullOrWhiteSpace(month))
            {
                throw new ArgumentException("month can not be empty", nameof(month));
            }

            if (string.IsNullOrWhiteSpace(day))
            {
                throw new ArgumentException("day can not be empty", nameof(day));
            }

            if (cultureInfo == null)
            {
                throw new ArgumentNullException(nameof(cultureInfo));
            }

            var parsedFourDigitYear = cultureInfo.Calendar.ToFourDigitYear(ParseInteger(year, cultureInfo));
            var parsedMonth = ParseInteger(month, cultureInfo);
            var parsedDay = ParseInteger(day, cultureInfo);

            return new DateTime(parsedFourDigitYear, parsedMonth, parsedDay);
        }

        public static int ParseInteger(string value, IFormatProvider cultureInfo)
        {
            if (TryParseInteger(value, cultureInfo, out int result))
                return result;

            throw new InvalidCastException();
        }

        public static bool TryParseInteger(string integer, IFormatProvider cultureInfo, out int result)
        {
            return int.TryParse
                (
                    integer,
                    NumberStyles.Any,
                    cultureInfo,
                    out result
                );
        }
    }
}
