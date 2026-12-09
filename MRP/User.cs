namespace MRP;

using MRP.Repositories;

using System.Security;
using System.Security.Cryptography;
using System.Text;

public sealed class User: Atom<User>, IAtom, _IAtom
{
    internal string? _Passwd = null;

    public User()
    {}
    
    protected override object _ObjectID
    {
        get { return Id; }
        set { Id = (int) value; }
    }
    
    // a user may only change / delete himself
    protected override void _CheckEditingSession(EditState state)
    {
        base._CheckEditingSession(state);

        if(state == EditState.Saving || state == EditState.Deleting)
        {
            if(_EditingSession!.UserId != Id)
            {
                throw new SecurityException("User is not allowed to modify this user.");
            }
        }
    }

    public int Id { get; set; } = 0;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FavoriteGenre { get; set; } = string.Empty;
    
    public void SetPassword(string password)
    {
        _Passwd = password;
    }
    
    /// <summary>
    /// registration is the only action that works without a session (nobody is logged in yet),
    /// so it saves directly through the repository instead of BeginEdit/Save
    /// </summary>
    public static User Register(string userName, string password, string email = "")
    {
        userName = userName.Trim();
        if(userName.Length < 3 || userName.Length > 50) { throw new ArgumentException("Username must have 3-50 characters."); }
        if(password.Length < 4) { throw new ArgumentException("Password must have at least 4 characters."); }

        UserRepository repo = (UserRepository) _Repository;
        if(repo.Exists(userName)) { throw new ConflictException("Username already exists."); }

        User user = new() { UserName = userName, Email = email };
        user.SetPassword(password);
        repo.Save(user);

        return user;
    }

    internal static string _HashPassword(string userName, string password)
    {
        StringBuilder rval = new();
        foreach(byte i in SHA256.HashData(Encoding.UTF8.GetBytes(userName + password)))
        {
            rval.Append(i.ToString("x2"));
        }

        return rval.ToString();
    }
}