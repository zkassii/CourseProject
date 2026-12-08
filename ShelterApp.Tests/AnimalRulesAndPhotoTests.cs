using Microsoft.AspNetCore.Http;
using ShelterApp.Models;
using ShelterApp.Services;
using Xunit;

namespace ShelterApp.Tests;

public class AnimalRulesTests
{
    [Fact]
    public void Apply_WhenAnimalAdopted_SetsReleaseDate()
    {
        var animal = new Animal
        {
            Status = AnimalStatus.Adopted
        };

        AnimalRules.Apply(animal);

        Assert.Equal(DateOnly.FromDateTime(DateTime.Today), animal.ReleaseDate);
    }

    [Fact]
    public void Apply_WhenAnimalAdopted_ClearsEnclosure()
    {
        var animal = new Animal
        {
            Status = AnimalStatus.Adopted,
            EnclosureId = 5
        };

        AnimalRules.Apply(animal);

        Assert.Null(animal.EnclosureId);
    }

    [Fact]
    public void Apply_WhenReleaseDateAlreadyExists_PreservesDate()
    {
        var releaseDate = new DateOnly(2025, 5, 10);

        var animal = new Animal
        {
            Status = AnimalStatus.Adopted,
            ReleaseDate = releaseDate
        };

        AnimalRules.Apply(animal);

        Assert.Equal(releaseDate, animal.ReleaseDate);
    }

    [Theory]
    [InlineData(AnimalStatus.Ready)]
    [InlineData(AnimalStatus.Quarantine)]
    [InlineData(AnimalStatus.Treatment)]
    [InlineData(AnimalStatus.Reserved)]
    public void Apply_WhenAnimalIsNotAdopted_ClearsReleaseDate(string status)
    {
        var animal = new Animal
        {
            Status = status,
            ReleaseDate = new DateOnly(2025, 1, 1)
        };

        AnimalRules.Apply(animal);

        Assert.Null(animal.ReleaseDate);
    }

    [Fact]
    public void Apply_WhenAnimalIsNotAdopted_PreservesEnclosure()
    {
        var animal = new Animal
        {
            Status = AnimalStatus.Ready,
            EnclosureId = 3
        };

        AnimalRules.Apply(animal);

        Assert.Equal(3, animal.EnclosureId);
    }
}

public class PhotoHelperTests
{
    private static IFormFile CreateFile(string fileName, long size = 100)
    {
        var stream = new MemoryStream(new byte[(int)size]);

        return new FormFile(stream, 0, size, "file", fileName);
    }

    [Theory]
    [InlineData("photo.jpg")]
    [InlineData("photo.jpeg")]
    [InlineData("photo.png")]
    [InlineData("photo.webp")]
    [InlineData("PHOTO.JPG")]
    public void Validate_WhenExtensionIsAllowed_ReturnsNull(string fileName)
    {
        var file = CreateFile(fileName);

        var result = PhotoHelper.Validate(file);

        Assert.Null(result);
    }

    [Theory]
    [InlineData("photo.gif")]
    [InlineData("photo.txt")]
    [InlineData("photo.pdf")]
    public void Validate_WhenExtensionIsNotAllowed_ReturnsError(string fileName)
    {
        var file = CreateFile(fileName);

        var result = PhotoHelper.Validate(file);

        Assert.Equal(
            "Допустимы только файлы JPG, PNG и WEBP",
            result);
    }

    [Fact]
    public void Validate_WhenFileIsLargerThanFiveMb_ReturnsError()
    {
        var file = CreateFile("photo.jpg", 5 * 1024 * 1024 + 1);

        var result = PhotoHelper.Validate(file);

        Assert.Equal(
            "Размер файла не должен превышать 5 МБ",
            result);
    }

    [Fact]
    public void Validate_WhenFileIsExactlyFiveMb_ReturnsNull()
    {
        var file = CreateFile("photo.jpg", 5 * 1024 * 1024);

        var result = PhotoHelper.Validate(file);

        Assert.Null(result);
    }

    [Fact]
    public async Task SaveAsync_CreatesFileInUploadsDirectory()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(directory);

        try
        {
            var file = CreateFile("animal.jpg", 10);

            var result = await PhotoHelper.SaveAsync(file, directory);

            Assert.StartsWith("/uploads/", result);
            Assert.EndsWith(".jpg", result);

            var savedFile = Path.Combine(
                directory,
                result.TrimStart('/').Replace(
                    '/',
                    Path.DirectorySeparatorChar));

            Assert.True(File.Exists(savedFile));
            Assert.Equal(10, new FileInfo(savedFile).Length);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void Delete_RemovesUploadedFile()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        var uploads = Path.Combine(directory, "uploads");
        Directory.CreateDirectory(uploads);

        try
        {
            var filePath = Path.Combine(uploads, "photo.jpg");
            File.WriteAllText(filePath, "test");

            PhotoHelper.Delete("/uploads/photo.jpg", directory);

            Assert.False(File.Exists(filePath));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void Delete_WhenPathIsNull_DoesNotThrow()
    {
        var exception = Record.Exception(
            () => PhotoHelper.Delete(null, Path.GetTempPath()));

        Assert.Null(exception);
    }

    [Fact]
    public void Delete_WhenPathIsOutsideUploads_DoesNotDeleteFile()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(directory);

        try
        {
            var filePath = Path.Combine(directory, "photo.jpg");
            File.WriteAllText(filePath, "test");

            PhotoHelper.Delete("/photo.jpg", directory);

            Assert.True(File.Exists(filePath));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}