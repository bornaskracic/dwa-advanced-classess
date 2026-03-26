# DWA+
## Session 1

In this and upcoming sessions, we will explore how web applications work at a lower level by writing REST web application from scratch (without using frameworks like `ASP.NET`, `Spring` or `Django`).
The idea is to recreate the entire workflow and logic of handling requests as it is done in aforemnetioned sophisticated (and also pretty opinionated :)) frameworks. \
In this session, we start by defining a simple TCP socket listener that accepts incoming connections and parses the data from the received TCP packet. Then, according to the information about the path and HTTP method that was sent in th request, appropriate registered action handler needs to be called. \
For now, that handler is a simple lambda function that writes the response data directly to the output stream. 

## Agenda
In the form of achievable goals, today's session has four goals:
```
1. Understand socket communication
2. Implement a basic TCP listener
3. Parse a raw HTTP request
4. Build a minimal routing system (similar to ASP.NET Core Minimal APIs)
```

## 1 Socket communication
A socket is an endpoint for communication between two machines over a network:
- Server listens on a socket
- Client connects to that socket
> Data is exchanged as **raw bytes**. We will have to prepare appropriate buffers when consuming the data from the request.
Therefore the simplified flow of the request handling (via direct socket communication):
1. Server creates a socket and binds it to an [IP + port]
2. Server listens for incoming connections
3. Client connects to the server
4. Client sends a request
5. Server sends back a response

> NOTE: Remember what `ports` are used for (which OSI layer?).

## 2 Basic TCP listener (server)

To implement TCP socket communication, we will use the provided `System.Net` C# library that provides basic networking functionality (IP addresses, DNS resolution, network endpoints) as well asp `System.Net.Sockets` that provides TCP/UDP communication, connection handling and data transmission.

[System.Net.Sockets.TcpListener](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.tcplistener?view=net-10.0) is an abstraction layer for sockets that binds to an endpoint (IP address + port combination) and listens for incoming TCP connections.
```C#
var listener = new TcpListener(IPAddress.Any, 5000);
```
And then to accept connections:
```C#
listener.Start();
```
This call binds the socket to the defined endpoint and starts listening for incoming connections.
```C#
var client = listener.AcceptTcpClient();
```
This is a **blocking call** that waits ("hangs") until a client connects. This method returns a `TcpClient` object representing that client connection. The lifecycle of the client object can be summarized as:
1. Client connects
2. Server accepts -> `TcpClient` instance is created
3. Data exchange
4. Connection closes

In order to read the data sent from the client and write response data back to the client, we will have to access the stream object:
```C#
var stream = client.GetStream();
```
This call returns a `NetworkStream` object that will be used to read text data from the request and write text data in the response. To actually read the textual (string) data from the request, we will have to prepare a buffer and read the data from the stream into the buffer:
```C#
byte[] buffer = new byte[4096];
int bytesRead = stream.Read(buffer, 0, buffer.Length);
string requestText = Encoding.UTF8.GetString(buffer, 0, bytesRead);
```
Once we are ready to create the response:
```C#
string response = "ok";
byte[] responseBytes = Encoding.UTF8.GetBytes(response);

stream.Write(responseBytes, 0, responseBytes.Length);
```
And aftewards:
```C#
client.Close();
```
Now server is free to process other client requests in the blocking `AcceptTcpClient` call.

> NOTE: Remeber how HTTP request/response data is structured.


## 3 Parsing raw HTTP request
As we have come to undestand, HTTP request is the specifically structured textual data that will be sent in bytes to the TCP listener socket (also called TCP server).

Once we read the target string from request byte stream (remember the aforementioned method of reading the data from stream using byte buffer and converting those bytes to string `UTF8` encoding).

The formal grammar of a HTTP request is as follows:

```ABNF
Request = Request-Line              
            *(( general-header        
                | request-header         
                | entity-header ) CRLF)  
          CRLF
          [ message-body ]      
```

> Formal grammar used in this example is **Augmented Backus–Naur Form (ABNF)**.

In more "practical" terms:
```HTTP
POST /users HTTP/1.1
Host: example.com
Content-Type: application/x-www-form-urlencoded
Content-Length: 49

name=FirstName+LastName&email=bsmth%40example.com
```
HTTP response has similar structure with the significant difference in the first line:
```HTTP
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 20

{ "message": "ok!" }
```

> Each line of a HTTP message is separated by the **CLRF** (`\r\n`) symbol. How can this information help you in parsing relevant HTTP request data?

## 4 Minimal routing
For a simple example, we would like to have the following handler schema:
```HTTP
GET /health -> handler1
GET /users  -> handler2
```
So we need to have a strategy for calling registered handlers (remember actions) when the request that contains target `route` and `method` is received by the TCP listener. If there is no handler that handles the given route+method combination, server should return generic `404 NOT FOUND` response.

1. `handler1` should return `200 OK` status code with simple string `ok!` in the response body.
2. `handler2` should return `200 OK` status code with html document that contains the unordered list of dummy users in its body. 


> Try to implement extensible routing system so that you can support different HTTP methods!