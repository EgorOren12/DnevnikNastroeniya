using System.Text.Json;
using DnevnikNastroeniya.Models.Api;
using Xunit;
namespace DnevnikNastroeniya.Tests;
/// <summary>
/// Описывает deep seek response tests в приложении
/// </summary>
public sealed class DeepSeekResponseTests
{
 /// <summary>
 /// Выполняет операцию: deserialize  usage  reads token counts
 /// </summary>
 [Fact] public void Deserialize_Usage_ReadsTokenCounts() { const string json = "{\"choices\":[{\"message\":{\"role\":\"assistant\",\"content\":\"ok\"}}],\"usage\":{\"prompt_tokens\":120,\"completion_tokens\":45,\"total_tokens\":165}}"; var result = JsonSerializer.Deserialize<DeepSeekResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); Assert.NotNull(result); Assert.Equal(120, result.usage?.prompt_tokens); Assert.Equal(45, result.usage?.completion_tokens); Assert.Equal(165, result.usage?.total_tokens); }
 /// <summary>
 /// Выполняет операцию: deserialize  without usage  leaves null
 /// </summary>
 [Fact] public void Deserialize_WithoutUsage_LeavesNull() { var result = JsonSerializer.Deserialize<DeepSeekResponse>("{\"choices\":[]}"); Assert.NotNull(result); Assert.Null(result.usage); }
}
