namespace DnevnikNastroeniya.Services
{
    /// <summary>
    /// Описывает i navigation service в приложении
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Выполняет операцию: navigate to login
        /// </summary>
        void NavigateToLogin();
        /// <summary>
        /// Выполняет операцию: navigate to registration
        /// </summary>
        void NavigateToRegistration();
        /// <summary>
        /// Выполняет операцию: navigate to main
        /// </summary>
        void NavigateToMain();
        /// <summary>
        /// Открывает модальное окно со сведениями о приложении
        /// </summary>
        void ShowAbout();
    }
}
