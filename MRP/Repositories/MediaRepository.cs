namespace MRP.Repositories;

using System.Data;

public sealed class MediaRepository: Repository<MediaEntry>, IRepository<MediaEntry>
{
    protected override string _TableName
    {
        get { return "media"; }
    }

    public override void Save(MediaEntry obj, Session? session = null)
    {
        using IDbConnection cn = _GetConnection();

        if(obj.Id == 0)
        {
            using IDbCommand cmd = cn.CreateCommand(
                "INSERT INTO media (title, description, media_type, release_year, genres, age_restriction, creator_id) " +
                "VALUES (@t, @d, @m, @y, @g, @a, @c) RETURNING id");
            obj.Id = Convert.ToInt32(cmd.WithParam("@t", obj.Title)
                                        .WithParam("@d", obj.Description)
                                        .WithParam("@m", obj.MediaType)
                                        .WithParam("@y", obj.ReleaseYear)
                                        .WithParam("@g", obj.Genres.ToArray())
                                        .WithParam("@a", obj.AgeRestriction)
                                        .WithParam("@c", obj.CreatorId).ExecuteScalar());
        }
        else
        {
            // creator_id is never updated
            using IDbCommand cmd = cn.CreateCommand(
                "UPDATE media SET title = @t, description = @d, media_type = @m, release_year = @y, " +
                "genres = @g, age_restriction = @a WHERE id = @id");
            cmd.WithParam("@t", obj.Title)
               .WithParam("@d", obj.Description)
               .WithParam("@m", obj.MediaType)
               .WithParam("@y", obj.ReleaseYear)
               .WithParam("@g", obj.Genres.ToArray())
               .WithParam("@a", obj.AgeRestriction)
               .WithParam("@id", obj.Id).ExecuteNonQuery();
        }
    }
    
    protected override MediaEntry _Refresh(MediaEntry obj, IDataReader re)
    {
        obj.Id = re.GetInt("id");
        obj.Title = re.GetString("title");
        obj.Description = re.GetString("description");
        obj.MediaType = re.GetString("media_type");
        obj.ReleaseYear = re.GetInt("release_year");
        obj.Genres = re.GetStringList("genres");
        obj.AgeRestriction = re.GetInt("age_restriction");
        obj.CreatorId = re.GetInt("creator_id");

        return obj;
    }
}