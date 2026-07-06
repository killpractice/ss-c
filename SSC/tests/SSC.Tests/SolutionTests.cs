namespace SSC.Tests
{
  public class SolutionTests
  {

    [Theory]
    [InlineData("a", "a1")]
    [InlineData("aa", "a2")]
    [InlineData("ab", "a1b1")]
    [InlineData("aab", "a2b1")]
    public void Encode_Returns_Correctly(string input, string expectedResult)
    {
      var result = Solution.Encode(new string(input));

      Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData("wwwwaaadexxxxxx", "w4a3d1e1x6")]
    [InlineData("aaaabbbccc", "a4b3c3")]
    [InlineData("abbbcdddd", "a1b3c1d4")]
    public void Encode_Returns_Correctly_TheProposedInputs(string input, string expectedResult)
    {
      var result = Solution.Encode(new string(input));

      Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void Encode_Returns_Correctly_ForEmptyString()
    {
      var input = string.Empty;
      var expectedResult = string.Empty;

      var result = Solution.Encode(new string(input));

      Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void Encode_Returns_StringEmpty_ForEmptyArr()
    {
      char[] input = [];
      var expectedResult = string.Empty;

      var result = Solution.Encode(new string(input));

      Assert.Equal(expectedResult, result);
    }
  }
}