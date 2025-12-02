using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MediaRatingsPlatform.BusinessLayer.Controllers
{
    internal static class  ControllerHelper
    {
        public static void SendOutputText(HttpListenerContext context, string message, int statusCode)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message);
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "text/plain";
            context.Response.ContentLength64 = buffer.Length;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
        }
    }
}
