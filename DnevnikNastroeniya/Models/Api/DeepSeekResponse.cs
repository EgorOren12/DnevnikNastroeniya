using System.Collections.Generic;

namespace DnevnikNastroeniya.Models.Api
{
    public class DeepSeekResponse
    {
        public List<ApiChoice>? choices { get; set; }
        public ApiUsage? usage { get; set; }
    }
}