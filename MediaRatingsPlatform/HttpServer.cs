using System;
using System.Net;
using MediaRatingsPlatform.BusinessLayer.Controllers;

public class HttpServer
{
    private readonly string _url;
    private HttpListener _listener;

    private readonly Dictionary<(string Path, string Method), Action<HttpListenerContext>> _routes
    = new()
    {
        {("/login", "POST"), UserController.LogIn},
        {("/register", "POST"), UserController.Register},
        {("/server", "GET"), UserController.TestDBConnection},
        {("/users", "GET"), UserController.GetAllUserConsole},
        {("/addMedia","POST"),MediaController.AddMedia},
        {("/getAllMedia","GET"),MediaController.GetAllMedia},
    };


    public HttpServer(string url)
    {
        _url = url;
        _listener = new HttpListener();
        _listener.Prefixes.Add(_url);
    }

    public void Start()
    {
        _listener.Start();
        Console.WriteLine($"Server läuft auf {_url}");
        foreach(var route in _routes)
        {
            Console.WriteLine(route.Key+" => "+route.Value.Method.Name);
        }

        while (true)
        {
            var context = _listener.GetContext();
            HandleRequest(context);
        }
    }

    public void Stop()
    {
        _listener.Stop();
    }

    private void HandleRequest(HttpListenerContext context)
    {
        var key = (context.Request.Url.AbsolutePath, context.Request.HttpMethod);

        //sucht im Dictionary
        if (_routes.TryGetValue(key, out var handler))
        {
            handler(context);
        }
        else
        {
            context.Response.StatusCode = 404;
            context.Response.Close();
        }
    }

}
