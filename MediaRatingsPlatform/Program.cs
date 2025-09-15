using System.Net;
using System.Text;

HttpListener listener = new HttpListener();
listener.Prefixes.Add("http://localhost:8080/");
listener.Start();

Console.WriteLine("Server läuft auf http://localhost:8080/");
Console.WriteLine("Drücke ENTER zum Beenden...");

try
{
    while (true) // Endlosschleife
    {
        var context = listener.GetContext(); // blockiert, bis Request kommt
        var request = context.Request;
        var response = context.Response;

        if (request.HttpMethod == "GET")
        {
            // JSON-String
            string responseJson = "{ \"message\": \"Hello, World!\" }";
            byte[] buffer = Encoding.UTF8.GetBytes(responseJson);

            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
        }
        else
        {
            response.StatusCode = 405; // Method Not Allowed
        }

        response.OutputStream.Close();
    }
}
catch (HttpListenerException)
{
    // Wird geworfen, wenn der Listener gestoppt wird
}
finally
{
    listener.Stop();
}

Console.ReadLine();
listener.Stop();
