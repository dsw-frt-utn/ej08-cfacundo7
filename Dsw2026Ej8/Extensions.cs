using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Dsw2026Ej8
{
    public static class Extensions
    {
        public static string ToProductCode(this string code)
        {
            if (code == null)
            {
                return "SIN-CODIGO";
            }

            string trimmedCode = code.Trim();
            string upperCode = trimmedCode.ToUpper();

            return Regex.Replace(upperCode, @"\s+", "-");
        }
    }
}
