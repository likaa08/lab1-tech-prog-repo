using Lab3.Core;
using Xunit;

namespace Lab3.Tests;

// Все тесты, которые обращаются к общему кубику, выполняем последовательно.
[CollectionDefinition("Dice", DisableParallelization = true)]
public class DiceCollection { }

[Collection("Dice")]
public class DiceTests {
    public DiceTests() { Dice.Instance.Reseed(2026); }

    [Fact]
    public void ReturnsSameInstance() => Assert.Same(Dice.Instance, Dice.Instance);

    [Fact]
    public void RollsStayWithinBounds() {
        int min = 1, max = 6;
        for (int i = 0; i < 100; i++) Assert.InRange(Dice.Instance.Roll(min, max), min, max);
    }

    [Fact]
    public void EqualBoundsReturnOnlyValue() {
        int value = 7;
        Assert.Equal(value, Dice.Instance.Roll(value, value));
    }

    [Fact]
    public void HandlesCertainOutcomes() {
        double impossible = 0, certain = 1;
        for (int i = 0; i < 100; i++) {
            Assert.False(Dice.Instance.Chance(impossible));
            Assert.True(Dice.Instance.Chance(certain));
        }
    }

    [Fact]
    public void PicksOnlyElement() {
        var element = new object();
        Assert.Same(element, Dice.Instance.Pick(new[] { element }));
    }

    [Fact]
    public void PicksElementFromList() {
        string[] options = ["меч", "щит", "посох"];
        for (int i = 0; i < 100; i++) Assert.Contains(Dice.Instance.Pick(options), options);
    }

    [Fact]
    public void ReseedRepeatsSequence() {
        int seed = 42, count = 10;
        Dice.Instance.Reseed(seed);
        int[] first = Enumerable.Range(0, count).Select(_ => Dice.Instance.Roll(1, 100)).ToArray();
        Dice.Instance.Reseed(seed);
        int[] repeated = Enumerable.Range(0, count).Select(_ => Dice.Instance.Roll(1, 100)).ToArray();
        Assert.Equal(first, repeated);
    }
}