using Lab3.Heroes;
using Lab3.Items;
using Lab3.Progress;
using Lab3.Storage;
using Xunit;

namespace Lab3.Tests;

public class FileHeroRepositoryTests : IDisposable {
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("heroes-test-");

    public void Dispose() => directory.Delete(recursive: true);

    [Fact]
    public void RestoresHeroThroughNewRepository() {
        var catalog = DefaultCatalog.Create();
        string file = Path.Combine(directory.FullName, "heroes.json");
        var writer = new FileHeroRepository(file, catalog);
        var original = new Hero.Builder().SetName("Артур").SetHeroClass(HeroClass.Warrior)
            .SetStarterKit(HeroClass.Warrior.GetStarterKit(catalog))
            .SetLevel(2).SetExperience(35).SetGold(175)
            .SetAchievements(new[] { Achievement.FirstBlood }).Build();

        writer.Save(original);
        var reader = new FileHeroRepository(file, DefaultCatalog.Create());
        var restored = reader.FindByName("Артур");

        Assert.NotNull(restored);
        Assert.NotSame(original, restored);
        Assert.Equal("Артур", restored.Name);
        Assert.Equal(HeroClass.Warrior, restored.HeroClass);
        Assert.Equal(2, restored.Level);
        Assert.Equal(35, restored.Experience);
        Assert.Equal(175, restored.Gold);
        Assert.Equal(original.Weapon.Code, restored.Weapon.Code);
        Assert.Equal(original.Armor.Code, restored.Armor.Code);
        Assert.Equal(new[] { Achievement.FirstBlood }, restored.Achievements);
    }

    [Fact]
    public void MissingFileMeansEmptyStorage() {
        var repository = new FileHeroRepository(Path.Combine(directory.FullName, "missing.json"), DefaultCatalog.Create());
        Assert.Empty(repository.FindAll());
        Assert.Null(repository.FindByName("Артур"));
    }
}