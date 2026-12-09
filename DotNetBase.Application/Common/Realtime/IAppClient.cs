namespace DotNetBase.Application.Common.Realtime
{
    // Server → client events of AppHub (strongly typed: Hub<IAppClient>).
    // Each method = one client-side handler, e.g. `connection.on("ReceiveX", ...)`.
    // Use Domain/Models DTOs as payloads; keep this file free of SignalR types.
    public interface IAppClient
    {
    }
}
