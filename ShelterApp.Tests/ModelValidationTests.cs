using System.ComponentModel.DataAnnotations;
using ShelterApp.Models;
using Xunit;

namespace ShelterApp.Tests;

public class ModelValidationTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            validateAllProperties: true);

        return results;
    }

    [Fact]
    public void AnimalInput_WhenNameIsEmpty_ReturnsValidationError()
    {
        var animal = new AnimalInput
        {
            Name = "",
            Species = "Кошка",
            Gender = "Самка",
            Status = AnimalStatus.Ready
        };

        var results = ValidateModel(animal);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(AnimalInput.Name)));
    }

    [Fact]
    public void AnimalInput_WhenSpeciesIsEmpty_ReturnsValidationError()
    {
        var animal = new AnimalInput
        {
            Name = "Мурка",
            Species = "",
            Gender = "Самка",
            Status = AnimalStatus.Ready
        };

        var results = ValidateModel(animal);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(AnimalInput.Species)));
    }

    [Fact]
    public void AnimalInput_WhenNameIsTooLong_ReturnsValidationError()
    {
        var animal = new AnimalInput
        {
            Name = new string('А', 51),
            Species = "Кошка",
            Gender = "Самка",
            Status = AnimalStatus.Ready
        };

        var results = ValidateModel(animal);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(AnimalInput.Name)));
    }

    [Fact]
    public void UserInput_WhenEmailIsInvalid_ReturnsValidationError()
    {
        var user = new UserInput
        {
            FullName = "Иван Иванов",
            Email = "invalid-email",
            RoleId = 1
        };

        var results = ValidateModel(user);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(UserInput.Email)));
    }

    [Fact]
    public void UserInput_WhenRoleIsNotSelected_ReturnsValidationError()
    {
        var user = new UserInput
        {
            FullName = "Иван Иванов",
            Email = "user@example.com",
            RoleId = null
        };

        var results = ValidateModel(user);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(UserInput.RoleId)));
    }

    [Fact]
    public void UserInput_WhenPasswordIsTooShort_ReturnsValidationError()
    {
        var user = new UserInput
        {
            FullName = "Иван Иванов",
            Email = "user@example.com",
            RoleId = 1,
            Password = "123"
        };

        var results = ValidateModel(user);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(UserInput.Password)));
    }

    [Fact]
    public void VetRecordInput_WhenAnimalIsNotSelected_ReturnsValidationError()
    {
        var record = new VetRecordInput
        {
            AnimalId = null,
            RecordType = "Осмотр",
            RecordDate = DateOnly.FromDateTime(DateTime.Today)
        };

        var results = ValidateModel(record);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(VetRecordInput.AnimalId)));
    }

    [Fact]
    public void VetRecordInput_WhenRecordTypeIsEmpty_ReturnsValidationError()
    {
        var record = new VetRecordInput
        {
            AnimalId = 1,
            RecordType = "",
            RecordDate = DateOnly.FromDateTime(DateTime.Today)
        };

        var results = ValidateModel(record);

        Assert.Contains(results, x =>
            x.MemberNames.Contains(nameof(VetRecordInput.RecordType)));
    }
}