using System.Net;

using MRP.Server;

namespace MRP.Handlers;

// POST /api/users/login -> token
public sealed class SessionHandler: Handler, IHandler
{
    public override bool Handle(HttpRestServerEventArgs e)
    {
        if((e.Path != "/api/users/login") || (e.Method != HttpMethod.Post)) { return false; }

        string userName = e.GetString("username") ?? string.Empty;
        string password = e.GetString("password") ?? string.Empty;

        if(userName.Length == 0 || password.Length == 0)
        {
            e.Respond(HttpStatusCode.BadRequest, new() { ["error"] = "username and password are required." });
            return true;
        }

        Session? session = Session.Create(userName, password);

        if(session is null)
        {
            e.Respond(HttpStatusCode.Unauthorized, new() { ["error"] = "Invalid username or password." });
        }
        else
        {
            e.Respond(HttpStatusCode.OK, new() { ["token"] = session.Token, ["userId"] = session.UserId });
        }

        return true;
    }
}