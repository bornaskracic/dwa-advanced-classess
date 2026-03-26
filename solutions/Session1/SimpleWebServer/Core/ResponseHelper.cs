using System.Net.Sockets;
using System.Text;

namespace Session1.SimpleWebServer.Core
{
    public class ResponseHelper
    {
        public static void Ok(NetworkStream stream, string content)
        {
            string response =
                   "HTTP/1.1 200 OK\r\n" +
                   "Content-Type: text/plain\r\n" +
                   "\r\n" +
                   content;

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
        }
    }
}
