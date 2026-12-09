namespace MRP;

using MRP.Repositories;

using System.Security.Cryptography;

// a login session = the authorization token, kept in memory (lost when the server restarts)
public sealed class Session
{
    private static readonly TimeSpan _Lifetime = TimeSpan.FromHours(8);

    private static readonly Dictionary<string, Session> _Sessions = new();

    private Session(User user)
    {
        Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        User = user;
        ExpiresAt = DateTime.UtcNow + _Lifetime;
    }

    // checks the credentials, returns a new session or null if they are wrong
    public static Session? Create(string userName, string password)
    {
        User? user = ((UserRepository) User._Repository).LogonUser(userName, password);
        if(user is null) { return null; }

        Session session = new(user);
        lock(_Sessions) { _Sessions.Add(session.Token, session); }

        return session;
    }

    // finds a session by token (null if unknown or expired)
    public static Session? Get(string token)
    {
        if(string.IsNullOrEmpty(token)) { return null; }

        lock(_Sessions)
        {
            if(_Sessions.TryGetValue(token, out Session? session))
            {
                if(session.ExpiresAt > DateTime.UtcNow) { return session; }
                _Sessions.Remove(token);
            }
        }

        return null;
    }
    
    public string Token { get; }

    public User User { get; }

    public DateTime ExpiresAt { get; }

    public int UserId => User.Id;

    public string UserName => User.UserName;

    public bool Valid
    {
        get
        {
            lock(_Sessions) { return _Sessions.ContainsKey(Token) && ExpiresAt > DateTime.UtcNow; }
        }
    }

    public void Close()
    {
        lock(_Sessions) { _Sessions.Remove(Token); }
    }
}