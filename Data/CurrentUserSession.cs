using Game.Models;

namespace Game.Data
{
    public static class CurrentUserSession
    {
        private static User _currentUser;

        public static void SetCurrentUser(User user)
        {
            _currentUser = user;
        }

        public static User GetCurrentUser()
        {
            return _currentUser;
        }

        public static int GetCurrentUserId()
        {
            return _currentUser?.Id ?? 0;
        }

        public static string GetCurrentUsername()
        {
            return _currentUser?.Username ?? "Guest";
        }

        public static void ClearCurrentUser()
        {
            _currentUser = null;
        }

        public static bool IsUserLoggedIn()
        {
            return _currentUser != null;
        }
    }
}
