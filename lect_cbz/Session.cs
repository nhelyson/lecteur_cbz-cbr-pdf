namespace lect_cbz
{
    public static class Session
    {
        private static int userId;
        private static string username;
        private static bool isAuthenticated = false;

        public static void SetUser(int id, string user)
        {
            userId = id;
            username = user;
            isAuthenticated = true;
        }

        public static int GetUserId()
        {
            return userId;
        }

        public static string GetUsername()
        {
            return username;
        }

        public static bool IsAuthenticated()
        {
            return isAuthenticated;
        }

        public static void Logout()
        {
            userId = 0;
            username = null;
            isAuthenticated = false;
        }
    }
}
