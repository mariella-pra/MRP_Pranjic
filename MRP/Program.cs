namespace MRP;

using MRP.Handlers;
using MRP.Repositories;
using MRP.Server;

internal class Program
{
    static void Main(string[] args)
    {
        // database check: shows immediately whether Docker/Postgres + init.sql are OK
        try
        {
            int users = Db.CountUsers();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[DB] Connected to PostgreSQL. Table 'users' exists ({users} rows).");
        }
        catch(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[DB] Database NOT reachable / not initialized. Did you run 'docker compose up -d'?");
            Console.WriteLine($"[DB] {ex.Message}");
        }

        // start the HTTP server
        int port = int.TryParse(Environment.GetEnvironmentVariable("MRP_PORT"), out int p) ? p : 8080;

        HttpRestServer svr = new(port);
        svr.RequestReceived += Handler.HandleEvent;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[HTTP] Listening on http://localhost:{port}/");
        Console.ResetColor();

        svr.Run();
    }
}