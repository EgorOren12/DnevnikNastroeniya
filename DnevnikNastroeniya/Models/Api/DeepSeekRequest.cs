using System.Collections.Generic;

namespace DnevnikNastroeniya.Models.Api
{
    /// <summary>
    /// Формирует запрос к API DeepSeek
    /// </summary>
    public class DeepSeekRequest
    {
        public string model { get; set; } = "deepseek-chat";
        /// <summary>
        /// Выполняет операцию new
        /// </summary>
        public List<ApiMessage> messages { get; set; } = new();
        public float temperature { get; set; } = 0.2f;
        public object response_format { get; set; } = new { type = "json_object" };
        public int max_tokens { get; set; } = 600;
    }
}