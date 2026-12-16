namespace DnevnikNastroeniya.Helpers
{
    /// <summary>
    /// Хранит текущее состояние приложения и данные активного пользователя
    /// </summary>
    public static class AppState
    {
        public static int CurrentClientId { get; set; }
        public static string CurrentUserName { get; set; }
    }
}