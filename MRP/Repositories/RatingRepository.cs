namespace MRP.Repositories;

using System.Data;

using Npgsql;

public sealed class RatingRepository: Repository<Rating>, IRepository<Rating>
{
    protected override string _TableName
    {
        get { return "ratings"; }
    }
    
    public override void Save(Rating obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();

        try
        {
            if(obj.Id == 0)
            {
                // new rating -> INSERT, the database creates id, timestamp and confirmed = false
                using IDbCommand cmd = cn.CreateCommand(
                    "INSERT INTO ratings (user_id, media_id, stars, comment) " +
                    "VALUES (@u, @m, @s, @c) RETURNING id, created_at");
                cmd.WithParam("@u", obj.UserId)
                   .WithParam("@m", obj.MediaId)
                   .WithParam("@s", obj.Stars)
                   .WithParam("@c", obj.Comment);

                using IDataReader re = cmd.ExecuteReader();
                if(re.Read())
                {
                    obj.Id = re.GetInt("id");
                    obj.CreatedAt = re.GetDateTime(re.GetOrdinal("created_at"));
                }
            }
            else
            {
                using IDbCommand cmd = cn.CreateCommand(
                    "UPDATE ratings SET stars = @s, comment = @c, confirmed = @f WHERE id = @id");
                cmd.WithParam("@s", obj.Stars)
                   .WithParam("@c", obj.Comment)
                   .WithParam("@f", obj.Confirmed)
                   .WithParam("@id", obj.Id).ExecuteNonQuery();
            }
        }
        catch(PostgresException ex) when(ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            // the table allows only one rating per user and media entry
            throw new ConflictException("You already rated this media entry.");
        }
    }

    protected override Rating _Refresh(Rating obj, IDataReader re)
    {
        obj.Id = re.GetInt("id");
        obj.UserId = re.GetInt("user_id");
        obj.MediaId = re.GetInt("media_id");
        obj.Stars = re.GetInt("stars");
        obj.Comment = re.GetString("comment");
        obj.Confirmed = re.GetBool("confirmed");
        obj.CreatedAt = re.GetDateTime(re.GetOrdinal("created_at"));

        return obj;
    }
}