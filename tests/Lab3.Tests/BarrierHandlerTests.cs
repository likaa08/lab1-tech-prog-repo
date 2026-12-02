using Lab3.Defense;
using Xunit;

namespace Lab3.Tests;

public class BarrierHandlerTests {
    public static TheoryData<int, int, int> DamageCases => new() {
        {0, 0, 0}, {10, 10, 0}, {30, 30, 0}, {40, 30, 10}
    };

    [Theory]
    [MemberData(nameof(DamageCases))]
    public void HandlesDamageBoundaries(int incoming, int absorbed, int remaining) {
        // Arrange
        var barrier = new BarrierHandler(30);
        var damage = new Damage(incoming);
        // Act
        barrier.Handle(damage);
        // Assert
        Assert.Equal(absorbed, damage.Absorbed);
        Assert.Equal(remaining, damage.Amount);
    }

    [Fact]
    public void SpendsCapacityAcrossHits() {
        var barrier = new BarrierHandler(30);
        var first = new Damage(20);
        var second = new Damage(20);
        var third = new Damage(20);
        barrier.Handle(first);
        barrier.Handle(second);
        barrier.Handle(third);
        Assert.Equal((20, 0), (first.Absorbed, first.Amount));
        Assert.Equal((10, 10), (second.Absorbed, second.Amount));
        Assert.Equal((0, 20), (third.Absorbed, third.Amount));
    }
}