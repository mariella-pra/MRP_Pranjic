using System.Net;
using System.Text.Json.Nodes;

using MRP.Server;

namespace MRP.Handlers;

/// <summary>
/// GET    /api/media          list all
/// POST   /api/media          create
/// GET    /api/media/{id}     read one
/// PUT    /api/media/{id}     update (creator only)
/// DELETE /api/media/{id}     delete (creator only)
/// 
/// all of them need a valid token
/// </summary>
public sealed class MediaHandler: Handler, IHandler
{
    public override bool Handle(HttpRestServerEventArgs e)
    {
        string[] s = e.Segments;
        if(s.Length < 2 || s.Length > 3 || s[0] != "api" || s[1] != "media") { return false; }

        // /api/media
        if(s.Length == 2)
        {
            if(e.Method == HttpMethod.Get)  { return _List(e); }
            if(e.Method == HttpMethod.Post) { return _Create(e); }
            return false;
        }

        // /api/media/{id}
        if(!IsId(s[2], out int id)) { return false; }

        if(e.Method == HttpMethod.Get)    { return _GetOne(e, id); }
        if(e.Method == HttpMethod.Put)    { return _Update(e, id); }
        if(e.Method == HttpMethod.Delete) { return _Delete(e, id); }

        return false;
    }

    private static bool _List(HttpRestServerEventArgs e)
    {
        if(RequireSession(e) is null) { return true; }

        JsonArray arr = new();
        foreach(MediaEntry m in MediaEntry._Repository.GetAll()) { arr.Add(_ToJson(m)); }

        e.RespondArray(HttpStatusCode.OK, arr);
        return true;
    }


    private static bool _GetOne(HttpRestServerEventArgs e, int id)
    {
        if(RequireSession(e) is null) { return true; }

        MediaEntry? media = MediaEntry._Repository.Get(id);
        if(media is null) { return _NotFound(e); }

        e.Respond(HttpStatusCode.OK, _ToJson(media));
        return true;
    }

    private static bool _Create(HttpRestServerEventArgs e)
    {
        Session? session = RequireSession(e);
        if(session is null) { return true; }

        MediaEntry media = new() { CreatorId = session.UserId };
        _Apply(media, e);
        media.Validate();

        media.BeginEdit(session);
        media.Save();

        e.Respond(HttpStatusCode.Created, _ToJson(media));
        return true;
    }

    private static bool _Update(HttpRestServerEventArgs e, int id)
    {
        Session? session = RequireSession(e);
        if(session is null) { return true; }

        MediaEntry? media = MediaEntry._Repository.Get(id);
        if(media is null) { return _NotFound(e); }
        if(!media.IsOwnedBy(session)) { return _Forbidden(e); }

        _Apply(media, e);
        media.Validate();

        media.BeginEdit(session);   // MediaEntry checks the creator again
        media.Save();

        e.Respond(HttpStatusCode.OK, _ToJson(media));
        return true;
    }

    private static bool _Delete(HttpRestServerEventArgs e, int id)
    {
        Session? session = RequireSession(e);
        if(session is null) { return true; }

        MediaEntry? media = MediaEntry._Repository.Get(id);
        if(media is null) { return _NotFound(e); }
        if(!media.IsOwnedBy(session)) { return _Forbidden(e); }

        media.BeginEdit(session);
        media.Delete();

        e.Respond(HttpStatusCode.NoContent);
        return true;
    }

    private static bool _NotFound(HttpRestServerEventArgs e)
    {
        e.Respond(HttpStatusCode.NotFound, new() { ["error"] = "Media entry not found." });
        return true;
    }

    private static bool _Forbidden(HttpRestServerEventArgs e)
    {
        e.Respond(HttpStatusCode.Forbidden, new() { ["error"] = "Only the creator may modify this media entry." });
        return true;
    }

    // copies the JSON body into the media entry
    private static void _Apply(MediaEntry m, HttpRestServerEventArgs e)
    {
        m.Title = e.GetString("title") ?? string.Empty;
        m.Description = e.GetString("description") ?? string.Empty;
        m.MediaType = (e.GetString("mediaType") ?? string.Empty).ToLowerInvariant();
        m.ReleaseYear = e.GetInt("releaseYear") ?? 0;
        m.Genres = e.GetStringList("genres") ?? new();
        m.AgeRestriction = e.GetInt("ageRestriction") ?? 0;
    }
    
    private static JsonObject _ToJson(MediaEntry m)
    {
        JsonArray genres = new();
        foreach(string g in m.Genres) { genres.Add(g); }

        return new()
        {
            ["id"] = m.Id,
            ["title"] = m.Title,
            ["description"] = m.Description,
            ["mediaType"] = m.MediaType,
            ["releaseYear"] = m.ReleaseYear,
            ["genres"] = genres,
            ["ageRestriction"] = m.AgeRestriction,
            ["creatorId"] = m.CreatorId
        };
    }
}