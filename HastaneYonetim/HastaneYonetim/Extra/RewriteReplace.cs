using System;
using System.Text.RegularExpressions;

namespace Extra
{
    public class RewriteReplace
    {
        public static string regexurl = @"(<.+?>|&nbsp;)";
        public static string ImageWords(string Baslik)
        {
            string Temp = "";
            Temp = Baslik.ToLower();
            Temp = Regex.Replace(Temp, regexurl, "");
            Temp = Temp.Replace(".jpg", ""); Temp.Replace(".png", "");
            Temp.Replace(".gif", ""); Temp.Replace(".jpeg", "");
            Temp.Replace(".tif", "");
            Temp = Temp.Replace("-", "-"); Temp = Temp.Replace(" ", "-");
            Temp = Temp.Replace("ç", "c"); Temp = Temp.Replace("ğ", "g");
            Temp = Temp.Replace("ı", "i"); Temp = Temp.Replace("ö", "o");
            Temp = Temp.Replace("ş", "s"); Temp = Temp.Replace("ü", "u");
            Temp = Temp.Replace("\"", ""); Temp = Temp.Replace("/", "");
            Temp = Temp.Replace("(", ""); Temp = Temp.Replace(")", "");
            Temp = Temp.Replace("{", ""); Temp = Temp.Replace("}", "");
            Temp = Temp.Replace("%", ""); Temp = Temp.Replace("&", "");
            Temp = Temp.Replace("+", ""); Temp = Temp.Replace(".", "-");
            Temp = Temp.Replace("?", ""); Temp = Temp.Replace(",", "-");
            Temp = Temp.Replace("’", ""); Temp = Temp.Replace("'", "");
            Temp = Temp.Replace("®", ""); Temp = Temp.Replace("|", "");
            Temp = Temp.Replace("°", ""); Temp = Temp.Replace("!", "");
            Temp = Temp.Replace("#", ""); Temp = Temp.Replace("“", "");
            Temp = Temp.Replace("”", ""); Temp = Temp.Replace("[", "");
            Temp = Temp.Replace("]", ""); Temp = Temp.Replace("@", "");
            Temp = Temp.Replace("$", ""); Temp = Temp.Replace("*", "");
            Temp = Temp.Replace("=", ""); Temp = Temp.Replace("'", "");
            Temp = Temp.Replace(":", ""); Temp = Temp.Replace(";", "");
            return Temp;
        }
    }
}
