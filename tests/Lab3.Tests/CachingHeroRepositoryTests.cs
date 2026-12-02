using Lab3.Heroes;
using Lab3.Items;
using Lab3.Storage;
using NSubstitute;
using Xunit;

namespace Lab3.Tests;

public class CachingHeroRepositoryTests {
    [Fact]
    public void LoadsLazily() {
        var storage = Substitute.For<IHeroRepository>();
        _ = new CachingHeroRepository(storage);
        Assert.Empty(storage.ReceivedCalls());
    }

    [Fact]
    public void ReadsStorageOnlyOnce() {
        var storage = Substitute.For<IHeroRepository>();
        var hero = Warrior("Артур");
        storage.FindAll().Returns(new[] { hero });
        var cache = new CachingHeroRepository(storage);

        var first = cache.FindByName("Артур");
        var second = cache.FindByName("Артур");

        Assert.Same(hero, first);
        Assert.Same(first, second);
        storage.Received(1).FindAll();
    }

    [Fact]
    public void CachesEmptyStorage() {
        var storage = Substitute.For<IHeroRepository>();
        storage.FindAll().Returns(Array.Empty<Hero>());
        var cache = new CachingHeroRepository(storage);
        Assert.Null(cache.FindByName("Никто"));
        Assert.Null(cache.FindByName("Никто"));
        storage.Received(1).FindAll();
    }

    [Fact]
    public void SavesToStorageAndUpdatesCache() {
        var storage = Substitute.For<IHeroRepository>();
        var oldHero = Warrior("Артур");
        storage.FindAll().Returns(new[] { oldHero });
        var cache = new CachingHeroRepository(storage);
        Assert.Same(oldHero, cache.FindByName("Артур"));
        var updated = Warrior("Артур");
        updated.AddGold(100);

        cache.Save(updated);

        storage.Received(1).Save(Arg.Is<Hero>(value => ReferenceEquals(value, updated)));
        Assert.Same(updated, cache.FindByName("Артур"));
        storage.Received(1).FindAll();
    }

    private static Hero Warrior(string name) => new Hero.Builder()
        .SetName(name).SetHeroClass(HeroClass.Warrior)
        .SetStarterKit(HeroClass.Warrior.GetStarterKit(DefaultCatalog.Create())).Build();
}