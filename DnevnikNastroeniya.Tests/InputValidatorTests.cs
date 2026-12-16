using DnevnikNastroeniya.Helpers;
using Xunit;
namespace DnevnikNastroeniya.Tests;
/// <summary>
/// Описывает input validator tests в приложении
/// </summary>
public sealed class InputValidatorTests
{
 /// <summary>
 /// Выполняет операцию: validate account  valid data  returns empty
 /// </summary>
 [Fact] public void ValidateAccount_ValidData_ReturnsEmpty() => Assert.Equal(string.Empty, InputValidator.ValidateAccount("student_01", "StrongPass123", "Иванов Иван"));
 [Theory] [InlineData("", "Введите логин.")] [InlineData("  ", "Введите логин.")] [InlineData("ab", "Логин должен содержать от 3 до 50 символов.")] public void ValidateAccount_InvalidLogin_ReturnsMessage(string login, string expected) => Assert.Equal(expected, InputValidator.ValidateAccount(login, "StrongPass123", "Иванов Иван"));
 /// <summary>
 /// Выполняет операцию: validate account  short password  returns message
 /// </summary>
 [Fact] public void ValidateAccount_ShortPassword_ReturnsMessage() => Assert.Equal("Пароль должен содержать от 8 до 128 символов.", InputValidator.ValidateAccount("student", "123", "Иванов Иван"));
}
