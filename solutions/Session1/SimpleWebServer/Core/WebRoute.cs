using System.Net.Sockets;

namespace Session1.SimpleWebServer.Core
{
    public record WebRoute
    {
        public HttpMethod Method { get; set; }
        public Action<NetworkStream> Handler { get; set; }
    }
}
