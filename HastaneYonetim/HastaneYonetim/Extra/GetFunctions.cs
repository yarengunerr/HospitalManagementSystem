using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Extra
{
    public class GetFunctions
    {
        public string GetIP()
        {
            string ip = "";
            if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (!string.IsNullOrEmpty(ip))
                {
                    string[] ipRange = ip.Split(",".ToCharArray());
                    ip = ipRange[0];
                }
            }
            if (string.IsNullOrEmpty(ip))
                if (HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"] != null)
                    ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"].ToString();
            ip = ip.Trim();
            return ip;
        }

    }
}
