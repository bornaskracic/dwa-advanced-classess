using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Session1.SimpleWebServer.Core
{
    public class WebApplication
    {
        public string Host { get; set; }
        public int Port { get; set; }

        private TcpListener _listener;

        private Dictionary<string, WebRoute> _routeMapping = new();

        public WebApplication(string host, int port)
        {
            Host = host;
            Port = port;

            _listener = new TcpListener(IPAddress.Parse(Host), Port);
        }

        public void Run()
        {
            _listener.Start();
            Console.WriteLine($"{DateTime.Now} [INFO] Web server listening on {Host}:{Port}");

            while (true)
            {
                var client = _listener.AcceptTcpClient();
                var stream = client.GetStream();

                byte[] buffer = new byte[4096];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                string requestText = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                //Console.WriteLine("Raw request:");
                //Console.WriteLine(requestText);

                // VERY naive parsing
                var lines = requestText.Split("\r\n");
                var requestLine = lines[0].Split(' ');

                string requestMethod = requestLine[0];
                string requestPath = requestLine[1];
                Console.WriteLine($"{DateTime.Now} [INFO] Recieved request: method={requestMethod}, path={requestPath}");


                if (_routeMapping.ContainsKey(requestPath) == false)
                    Produce404NotFound(stream);
                else if (_routeMapping.Any(v => v.Value.Method.ToString() == requestMethod) == false)
                    Produce405MethodNotAllowed(stream, requestMethod, requestPath);
                else
                    _routeMapping[requestPath].Handler.Invoke(stream);
                
                
                client.Close();
            }
        }

        public void HandleGet(string path, Action<NetworkStream> handler)
        {
            _routeMapping[path] = new WebRoute() { Method = HttpMethod.GET, Handler = handler };
        }

        private void Produce404NotFound(NetworkStream stream)
        {
            string response =
                   "HTTP/1.1 404 NOT FOUND\r\n" +
                    "Content-Type: text/plain\r\n" +
                   "\r\n" +
                   "Requested resource not found.";

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
        }

        private void Produce405MethodNotAllowed(NetworkStream stream, string method, string path)
        {
            string response =
                   "HTTP/1.1 405 METHOD NOT ALLOWED\r\n" +
                   "Content-Type: text/plain\r\n" +
                   "\r\n" +
                   $"Method [{method}] not allowed on path: {path}";

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
        }

    }
}
