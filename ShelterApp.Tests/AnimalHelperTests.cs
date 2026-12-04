using ShelterApp.Services;
using Xunit;

namespace ShelterApp.Tests;

public class AnimalHelperTests
{
    [Fact]
    public void AgeText_WhenBirthDateIsNull_ReturnsUnknownAge()
    {
        // Arrange
        DateOnly? birth = null;

        // Act
        var result = AnimalHelper.AgeText(birth);

        // Assert
        Assert.Equal("возраст неизвестен", result);
    }

    [Theory]
    [InlineData(0, "меньше месяца")]
    [InlineData(1, "1 мес.")]
    [InlineData(5, "5 мес.")]
    [InlineData(11, "11 мес.")]
    public void AgeText_WhenLessThanOneYear_ReturnsMonths(int monthsAgo, string expected)
    {
        // Arrange
        var birth = DateOnly.FromDateTime(DateTime.Today.AddMonths(-monthsAgo));

        // Act
        var result = AnimalHelper.AgeText(birth);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1, "1 год")]
    [InlineData(2, "2 года")]
    [InlineData(5, "5 лет")]
    [InlineData(21, "21 год")]
    public void AgeText_WhenOneYearOrMore_ReturnsYears(int yearsAgo, string expected)
    {
        // Arrange
        var birth = DateOnly.FromDateTime(DateTime.Today.AddYears(-yearsAgo));

        // Act
        var result = AnimalHelper.AgeText(birth);

        // Assert
        Assert.Equal(expected, result);
    }
}