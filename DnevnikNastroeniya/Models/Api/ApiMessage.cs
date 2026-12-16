namespace DnevnikNastroeniya.Models.Api
{
    /// <summary>
    /// Хранит сообщение для запроса или ответа языковой модели
    /// </summary>
    public class ApiMessage
    {
        public string role { get; set; }
        public string content { get; set; }
    }
}