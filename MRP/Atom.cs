namespace MRP;

using MRP.Repositories;

using System.Security;

/// <summary>
/// Base class of all domain objects (User, MediaEntry, Rating ...)
/// Every change goes through an "editing session": BeginEdit(session) -> change -> Save()/Delete()
/// The concrete class decides in _CheckEditingSession who may do that (e.g. only the creator)
/// </summary>
public abstract class Atom<T>: IAtom, _IAtom where T: class, IAtom, new()
{
    protected abstract object _ObjectID { get; set; }

    protected Session? _EditingSession = null;

    protected internal static IRepository<T> _Repository = Repository<T>.For<T>();

    protected virtual void _CheckEditingSession(EditState state)
    {
        if(state == EditState.None || state == EditState.Refreshing) return;

        if(_EditingSession is null) { throw new InvalidOperationException("No editing session."); }
        if(!_EditingSession.Valid) { throw new SecurityException("Session is not valid."); }
    }
    
    public virtual void BeginEdit(Session? session)
    {
        if(session is null) { throw new SecurityException("No session."); }
        if(!session.Valid)  { throw new SecurityException("Session is not valid."); }

        _EditingSession = session;
    }
    
    public virtual void Delete()
    {
        _CheckEditingSession(EditState.Deleting);

        _Repository.Delete((T)(object) this, _EditingSession);
        _EditingSession = null;
    }
    
    public void Refresh()
    {
        _CheckEditingSession(EditState.Refreshing);

        _Repository.Refresh(((T)(object) this), _EditingSession);
        _EditingSession = null;
    }

    public void Save()
    {
        _CheckEditingSession(EditState.Saving);

        _Repository.Save((T)(object) this, _EditingSession);
        _EditingSession = null;
    }
    
    object _IAtom.ObjectID
    {
        get { return _ObjectID; }
        set { _ObjectID = value; }
    }

    protected enum EditState: int
    {
        None = 0,
        Saving = 1,
        Deleting = 2,
        Refreshing = 4
    }
}