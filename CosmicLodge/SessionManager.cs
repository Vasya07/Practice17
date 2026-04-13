namespace CosmicLodge.Helpers
{
    public static class SessionManager
    {
        public static Users CurrentUser { get; set; }

        public static bool IsAuthenticated => CurrentUser != null;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}