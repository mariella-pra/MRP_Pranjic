namespace MRP.Repositories;

using System.Data;

using Npgsql;

public sealed class UserRepository: Repository<User>, IRepository<User>
{
    protected override string _TableName
    {
        get { return "users"; }
    }
    
    public bool Exists(string userName)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand("SELECT 1 FROM users WHERE username = @u");

        return cmd.WithParam("@u", userName).ExecuteScalar() is not null;
    }
    
    public override void Save(User obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();

        try
        {
            if(obj.Id == 0)
            {
                // new user -> INSERT, the database creates the id
                if(obj._Passwd is null) { throw new InvalidOperationException("A new user needs a password."); }

                using IDbCommand cmd = cn.CreateCommand(
                    "INSERT INTO users (username, password_hash, email, favorite_genre) " +
                    "VALUES (@u, @h, @e, @g) RETURNING id");
                obj.Id = Convert.ToInt32(cmd.WithParam("@u", obj.UserName)
                                            .WithParam("@h", User._HashPassword(obj.UserName, obj._Passwd))
                                            .WithParam("@e", obj.Email)
                                            .WithParam("@g", obj.FavoriteGenre).ExecuteScalar());
            }
            else
            {
                // existing user -> UPDATE (username can not be changed)
                using IDbCommand cmd = cn.CreateCommand(
                    "UPDATE users SET email = @e, favorite_genre = @g WHERE id = @id");
                cmd.WithParam("@e", obj.Email)
                   .WithParam("@g", obj.FavoriteGenre)
                   .WithParam("@id", obj.Id).ExecuteNonQuery();

                if(obj._Passwd is not null)
                {
                    using IDbCommand cmd2 = cn.CreateCommand("UPDATE users SET password_hash = @h WHERE id = @id");
                    cmd2.WithParam("@h", User._HashPassword(obj.UserName, obj._Passwd))
                        .WithParam("@id", obj.Id).ExecuteNonQuery();
                }
            }

            obj._Passwd = null;
        }
        catch(PostgresException ex) when(ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            // two people registering the same name at the same moment
            throw new ConflictException("Username already exists.");
        }
    }
    
    protected override User _Refresh(User obj, IDataReader re)
    {
        obj.Id = re.GetInt("id");
        obj.UserName = re.GetString("username");
        obj.Email = re.GetString("email");
        obj.FavoriteGenre = re.GetString("favorite_genre");

        return obj;
    }

    // returns the user if the password is correct, otherwise null
    internal User? LogonUser(string name, string password)
    {
        using IDbConnection cn = _GetConnection();
        using IDbCommand cmd = cn.CreateCommand("SELECT * FROM users WHERE username = @u AND password_hash = @h");
        using IDataReader re = cmd.WithParam("@u", name)
                                  .WithParam("@h", User._HashPassword(name, password)).ExecuteReader();

        if(re.Read())
        {
            return _Refresh(new User(), re);
        }

        return null;
    }
}