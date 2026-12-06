namespace AdventureGame.Tests;

public class InputNormalizationTests
{
	[Theory]
	[InlineData("  go   EaSt  ", "GO   EAST")]
	[InlineData("look", "LOOK")]
	[InlineData("   ", "")]
	public void NormalizeInput_TrimsAndUppercases(string input, string expected)
	{
		Assert.Equal(expected, Program.NormalizeInput(input));
	}

	[Fact]
	public void NormalizeInput_EndOfInputBecomesQuit()
	{
		Assert.Equal(Program.QUIT, Program.NormalizeInput(null));
	}
}
