namespace MRP.Handlers;

using MRP.Server;

public interface IHandler
{
    public bool Handle(HttpRestServerEventArgs e);
}