namespace DotNetBase.WebAPI.Realtime
{
    public static class HubRoutes
    {
        // Every hub MUST be mapped under this prefix: the JWT handler reads `access_token` from the query only here.
        public const string Prefix = "/hubs";

        public const string App = Prefix + "/app";
    }
}
