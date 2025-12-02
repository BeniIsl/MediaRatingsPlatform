using System.Net;

string url = "http://localhost:8080/";
HttpServer server = new HttpServer(url);

try
{
    server.Start();
}
catch (HttpListenerException)
{
    Console.WriteLine("Server wurde gestoppt.");
}
