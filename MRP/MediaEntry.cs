namespace MRP;

using System.Security;

public sealed class MediaEntry: Atom<MediaEntry>, IAtom, _IAtom
{
    public static readonly string[] MediaTypes = { "movie", "series", "game" };
    
    public MediaEntry()
    {}
    
    protected override object _ObjectID
    {
        get { return Id; }
        set { Id = (int) value; }
    }

    // only the creator may edit or delete a media entry
    protected override void _CheckEditingSession(EditState state)
    {
        base._CheckEditingSession(state);

        if(state == EditState.Saving || state == EditState.Deleting)
        {
            if(_EditingSession!.UserId != CreatorId)
            {
                throw new SecurityException("Only the creator may modify this media entry.");
            }
        }
    }

    public int Id { get; set; } = 0;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string MediaType { get; set; } = string.Empty;

    public int ReleaseYear { get; set; } = 0;

    public List<string> Genres { get; set; } = new();

    public int AgeRestriction { get; set; } = 0;

    public int CreatorId { get; set; } = 0;
    
    public bool IsOwnedBy(Session session)
    {
        return session.UserId == CreatorId;
    }

    // throws ArgumentException (400) if the data is not acceptable
    public void Validate()
    {
        if(string.IsNullOrWhiteSpace(Title) || Title.Length > 200) { throw new ArgumentException("title is required (max. 200 characters)."); }
        if(!MediaTypes.Contains(MediaType)) { throw new ArgumentException("mediaType must be one of: " + string.Join(", ", MediaTypes) + "."); }
        if(ReleaseYear < 1888 || ReleaseYear > DateTime.UtcNow.Year + 5) { throw new ArgumentException("releaseYear is not valid."); }
        if(AgeRestriction < 0 || AgeRestriction > 18) { throw new ArgumentException("ageRestriction must be between 0 and 18."); }
    }
}