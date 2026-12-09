using System.Net;

using MRP.Server;

namespace MRP.Handlers;

// POST /api/users/register
public sealed class UserHandler: Handler, IHandler
{
    public override bool Handle(HttpRestServerEventArgs e)
    {
        if((e.Path != "/api/users/register") || (e.Method != HttpMethod.Post)) { return false; }

        User user = User.Register(e.GetString("username") ?? string.Empty,
                                  e.GetString("password") ?? string.Empty,
                                  e.GetString("email") ?? string.Empty);

        e.Respond(HttpStatusCode.Created, new() { ["id"] = user.Id, ["username"] = user.UserName });
        return true;
    }
}