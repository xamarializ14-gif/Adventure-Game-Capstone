
using AdventureGame;

namespace AdventureGame.Tests;

public class InputTests
{
    [Theory]
    [InlineData(" north ", "NORTH")]
    [InlineData(" go   EaSt ", "GO   EAST")]
    [InlineData("look", "LOOK")]
    [InlineData("   ", "")]
    public void NormalizeInput_NormalizesText(
        string input,
        string expected)
    {
        Assert.Equal(expected, Program.NormalizeInput(input));
    }

    [Fact]
    public void NormalizeInput_NullReturnsQuit()
    {
        Assert.Equal("QUIT", Program.NormalizeInput(null));
    }
}
