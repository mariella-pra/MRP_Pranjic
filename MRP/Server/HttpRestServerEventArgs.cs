namespace MRP.Server;

using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;

public class HttpRestServerEventArgs: EventArgs
{
    public HttpRestServerEventArgs(HttpListenerContext context)
    {
        Context = context;

        Method = HttpMethod.Parse(context.Request.HttpMethod);
        Path = context.Request.Url?.AbsolutePath ?? string.Empty;
        Segments = Path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        Query = context.Request.QueryString;

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"Received: {Method} {Path}");

        Body = string.Empty;
        Content = new();

        if(context.Request.HasEntityBody)
        {
            using StreamReader re = new(context.Request.InputStream, context.Request.ContentEncoding);
            Body = re.ReadToEnd();

            try { Content = JsonNode.Parse(Body)?.AsObject() ?? new(); }
            catch(Exception) { InvalidBody = true; }
        }
    }
    
    public HttpListenerContext Context { get; }

    public HttpMethod Method { get; }

    // e.g. "/api/media/5"
    public string Path { get; }

    // path split into parts, e.g. ["api", "media", "5"]
    public string[] Segments { get; }

    // query string parameters (?title=...&amp;genre=...)
    public NameValueCollection Query { get; }

    public string Body { get; }

    public JsonObject Content { get; }

    // true if the request had a body that is not a valid JSON object
    public bool InvalidBody { get; }
    
    // the session for the "Authorization: Bearer &lt;token&gt;" header, or null
    public Session? Session
    {
        get
        {
            string header = Context.Request.Headers["Authorization"] ?? string.Empty;
            if(!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) { return null; }

            return Session.Get(header[7..].Trim());
        }
    }
    
    // typed access to the JSON body (wrong type -> ArgumentException -> HTTP 400)

    public string? GetString(string key)
    {
        JsonNode? n = Content[key];
        if(n is null) { return null; }

        try { return n.GetValue<string>(); }
        catch(Exception) { throw new ArgumentException($"Field '{key}' must be a string."); }
    }

    public int? GetInt(string key)
    {
        JsonNode? n = Content[key];
        if(n is null) { return null; }

        try { return n.GetValue<int>(); }
        catch(Exception) { throw new ArgumentException($"Field '{key}' must be an integer."); }
    }
    
    public List<string>? GetStringList(string key)
    {
        JsonNode? n = Content[key];
        if(n is null) { return null; }
        if(n is not JsonArray arr) { throw new ArgumentException($"Field '{key}' must be an array of strings."); }

        List<string> rval = new();
        foreach(JsonNode? item in arr)
        {
            try { rval.Add(item!.GetValue<string>()); }
            catch(Exception) { throw new ArgumentException($"Field '{key}' must be an array of strings."); }
        }
        return rval;
    }
    
    // responding
    public bool Responded
    {
        get; set;
    } = false;

    public void Respond(HttpStatusCode statusCode, JsonObject? content = null)
    {
        _Respond((int) statusCode, content);
    }

    public void Respond(int statusCode, JsonObject? content = null)
    {
        _Respond(statusCode, content);
    }

    public void RespondArray(HttpStatusCode statusCode, JsonArray content)
    {
        _Respond((int) statusCode, content);
    }

    private void _Respond(int statusCode, JsonNode? content)
    {
        if(Responded) { return; }
        Responded = true;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Responding: {statusCode}");

        byte[] buffer = Encoding.UTF8.GetBytes(content?.ToJsonString() ?? string.Empty);

        HttpListenerResponse response = Context.Response;
        response.StatusCode = statusCode;
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = buffer.Length;

        using Stream output = response.OutputStream;
        output.Write(buffer, 0, buffer.Length);
    }
}