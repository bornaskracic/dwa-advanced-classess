using Session1.SimpleWebServer.Core;

var app = new WebApplication("127.0.0.1", 5000);

app.HandleGet("/api/health", (stream) =>
{
    ResponseHelper.Ok(stream, "hello!");
});

app.Run();
