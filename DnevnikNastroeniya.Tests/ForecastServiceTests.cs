using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Services;
using Moq;
using Xunit;
namespace DnevnikNastroeniya.Tests;
/// <summary>
/// Описывает forecast service tests в приложении
/// </summary>
public sealed class ForecastServiceTests
{
 /// <summary>
 /// Выполняет операцию: generate async  delegates to strategy
 /// </summary>
 [Fact] public async Task GenerateAsync_DelegatesToStrategy() { var expected = new Forecast { Mood_Forecast = "Стабильное настроение" }; var mock = new Mock<IForecastStrategy>(MockBehavior.Strict); mock.Setup(x => x.GenerateForecastAsync(42)).ReturnsAsync(expected); var service = new ForecastService(mock.Object); var actual = await service.GenerateAsync(42); Assert.Same(expected, actual); mock.Verify(x => x.GenerateForecastAsync(42), Times.Once); }
 /// <summary>
 /// Выполняет операцию: generate async  propagates strategy exception
 /// </summary>
 [Fact] public async Task GenerateAsync_PropagatesStrategyException() { var mock = new Mock<IForecastStrategy>(); mock.Setup(x => x.GenerateForecastAsync(7)).ThrowsAsync(new InvalidOperationException("Нет записей для анализа.")); var service = new ForecastService(mock.Object); var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.GenerateAsync(7)); Assert.Equal("Нет записей для анализа.", ex.Message); }
}
