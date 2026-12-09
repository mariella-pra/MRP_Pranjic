namespace MRP;

using System.Security;

public sealed class Rating: Atom<Rating>, IAtom, _IAtom
{
    public Rating()
    {}
    
    protected override object _ObjectID
    {
        get { return Id; }
        set { Id = (int) value; }
    }
    
    // only the creator may edit or delete a rating
    protected override void _CheckEditingSession(EditState state)
    {
        base._CheckEditingSession(state);

        if(state == EditState.Saving || state == EditState.Deleting)
        {
            if(_EditingSession!.UserId != UserId)
            {
                throw new SecurityException("Only the creator may modify this rating.");
            }
        }
    }
    
    public int Id { get; set; } = 0;

    public int UserId { get; set; } = 0;

    public int MediaId { get; set; } = 0;

    public int Stars { get; set; } = 0;

    public string Comment { get; set; } = string.Empty;

    // ratings are hidden until the creator confirms them
    public bool Confirmed { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.MinValue;

    // throws ArgumentException (400) if the data is not acceptable
    public void Validate()
    {
        if(Stars < 1 || Stars > 5) { throw new ArgumentException("stars must be between 1 and 5."); }
    }
}