using FluentAssertions;
using Xunit;

public class SampleUnit
{
    [Fact]
    public void Sanity() => 10.Should().Be(10);
}
