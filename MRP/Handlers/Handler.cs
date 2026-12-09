using System.Net;
using System.Reflection;
using System.Security;

using MRP.Server;

namespace MRP.Handlers;

/// <summary>
/// base class of all handlers, all classes that implement IHandler are found automatically,
/// every request is offered to each of them until one responds
/// </summary>
public abstract class Handler: IHandler
{
    private static readonly List<IHandler> _Handlers = _GetHandlers();
    private static List<IHandler> _GetHandlers()
    {
        List<IHandler> rval = new();

        foreach(Type i in Assembly.GetExecutingAssembly().GetTypes()
               .Where(m => m.IsAssignableTo(typeof(IHandler)) && !m.IsAbstract))
        {
            try
            {
                IHandler? h = (IHandler?) Activator.CreateInstance(i);
                if(h is not null) { rval.Add(h); }
            }
            catch(Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Failed to create instance of {i.Name}.");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(ex.ToString());
            }
        }
        return rval;
    }
    
    public static void HandleEvent(object? sender, HttpRestServerEventArgs e)
    {
        if(e.InvalidBody)
        {
            e.Respond(HttpStatusCode.BadRequest, new() { ["error"] = "Request body is not valid JSON." });
            return;
        }

        foreach(IHandler i in _Handlers)
        {
            try { i.Handle(e); }
            catch(Exception ex) { _HandleException(i, e, ex); }

            if(e.Responded) { break; }
        }
    }
    
    // maps exceptions to HTTP status codes
    private static void _HandleException(IHandler handler, HttpRestServerEventArgs e, Exception ex)
    {
        if(e.Responded) { return; }

        switch(ex)
        {
            case SecurityException:
                e.Respond(HttpStatusCode.Forbidden, new() { ["error"] = ex.Message });
                break;
            case ConflictException:
                e.Respond(HttpStatusCode.Conflict, new() { ["error"] = ex.Message });
                break;
            case ArgumentException:
                e.Respond(HttpStatusCode.BadRequest, new() { ["error"] = ex.Message });
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[{handler.GetType().Name}]: Exception while handling ({e.Method}) {e.Path} - {ex}");
                e.Respond(HttpStatusCode.InternalServerError, new() { ["error"] = "Internal server error." });
                break;
        }
    }
    
    // returns the session of the request, or answers 401 and returns null
    protected static Session? RequireSession(HttpRestServerEventArgs e)
    {
        Session? session = e.Session;

        if(session is null || !session.Valid)
        {
            e.Respond(HttpStatusCode.Unauthorized, new() { ["error"] = "Missing or invalid token." });
            return null;
        }

        return session;
    }
    
    protected static bool IsId(string segment, out int id)
    {
        return int.TryParse(segment, out id) && id > 0;
    }
    
    public abstract bool Handle(HttpRestServerEventArgs e);
}