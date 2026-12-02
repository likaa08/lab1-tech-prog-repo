using Lab3.Defense;
using NSubstitute;
using Xunit;

namespace Lab3.Tests;

[Collection("Dice")]
public class EvasionHandlerTests {
    [Fact]
    public void EvadesAndStopsChain() {
        var handler = new EvasionHandler(1.0);
        var next = Substitute.For<DamageHandler>();
        handler.SetNext(next);
        var damage = new Damage(40);

        handler.Handle(damage);

        Assert.Equal(0, damage.Amount);
        Assert.True(damage.IsEvaded);
        next.DidNotReceive().Handle(Arg.Any<Damage>());
    }

    [Fact]
    public void ForwardsDamageWhenRollFails() {
        var handler = new EvasionHandler(0.0);
        var next = Substitute.For<DamageHandler>();
        handler.SetNext(next);
        var damage = new Damage(40);

        handler.Handle(damage);

        Assert.Equal(40, damage.Amount);
        Assert.False(damage.IsEvaded);
        next.Received(1).Handle(Arg.Is<Damage>(value => ReferenceEquals(value, damage)));
    }
}