namespace MRP.Server;

using System;
using System.Net;
using System.Threading.Tasks;

public sealed class HttpRestServer
{
    private readonly HttpListener _Listener;

    public event EventHandler<HttpRestServerEventArgs>? RequestReceived;
    
    public HttpRestServer(int port = 8080)
    {
        _Listener = new();
        _Listener.Prefixes.Add($"http://localhost:{port}/");
    }
    
    public bool Running
    {
        get; private set;
    }
    
    public void Stop()
    {
        _Listener.Close();
        Running = false;
    }
    
    public void Run()
    {
        _Listener.Start();
        Running = true;

        while(Running)
        {
            HttpListenerContext context = _Listener.GetContext();

            _ = Task.Run(() =>
            {
                HttpRestServerEventArgs? args = null;
                try
                {
                    args = new(context);
                    RequestReceived?.Invoke(this, args);

                    if(!args.Responded)
                    {
                        args.Respond(HttpStatusCode.NotFound, new() { ["error"] = "Endpoint not found." });
                    }
                }
                catch(Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[HttpRestServer]: Unhandled exception - {ex.Message}");

                    try
                    {
                        if(args is null || !args.Responded)
                        {
                            context.Response.StatusCode = 500;
                            context.Response.Close();
                        }
                    }
                    catch(Exception) { /* client already gone */ }
                }
            });
        }
    }
}