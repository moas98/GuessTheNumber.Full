namespace Game.Logic.Tests;

public class GameLogicTests
{
    [Theory]
    [InlineData("1234", true)]
    [InlineData("0000", true)]
    [InlineData("9999", true)]
    [InlineData("1111", true)]
    [InlineData("123", false)]
    [InlineData("12345", false)]
    [InlineData("abcd", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidCode_ShouldValidateCorrectly(string code, bool expected)
    {
        // Act
        var result = GameLogic.IsValidCode(code);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1234", "1234", 4, 0)] // All hits
    [InlineData("1234", "5678", 0, 0)] // No matches
    [InlineData("1234", "1243", 2, 2)] // 2 hits (1,2), 2 blows (4,3)
    [InlineData("1234", "4321", 0, 4)] // All blows
    [InlineData("1234", "1000", 1, 0)] // 1 hit (1)
    [InlineData("1234", "2000", 0, 1)] // 1 blow (2)
    public void EvaluateGuess_BasicCases_ShouldCalculateCorrectly(string secret, string guess, int expectedHits, int expectedBlows)
    {
        // Act
        var (hits, blows) = GameLogic.EvaluateGuess(secret, guess);

        // Assert
        Assert.Equal(expectedHits, hits);
        Assert.Equal(expectedBlows, blows);
    }

    [Theory]
    [InlineData("1111", "1111", 4, 0)] // All same, all hits
    [InlineData("1111", "1000", 1, 0)] // One hit, no blows
    [InlineData("1111", "2111", 3, 0)] // Three hits
    [InlineData("1122", "2211", 0, 4)] // All blows with repeated digits
    [InlineData("1122", "1212", 2, 2)] // Mixed with repeated digits
    [InlineData("1123", "1321", 2, 2)] // 1 and 2 are hits, 3 and 1 are blows
    public void EvaluateGuess_RepeatedDigits_ShouldHandleCorrectly(string secret, string guess, int expectedHits, int expectedBlows)
    {
        // Act
        var (hits, blows) = GameLogic.EvaluateGuess(secret, guess);

        // Assert
        Assert.Equal(expectedHits, hits);
        Assert.Equal(expectedBlows, blows);
    }

    [Theory]
    [InlineData("0000", "0000", 4, 0)]
    [InlineData("9999", "9999", 4, 0)]
    [InlineData("0000", "1111", 0, 0)]
    [InlineData("0000", "0001", 3, 0)]
    [InlineData("9999", "9998", 3, 0)]
    public void EvaluateGuess_EdgeCases_ShouldHandleCorrectly(string secret, string guess, int expectedHits, int expectedBlows)
    {
        // Act
        var (hits, blows) = GameLogic.EvaluateGuess(secret, guess);

        // Assert
        Assert.Equal(expectedHits, hits);
        Assert.Equal(expectedBlows, blows);
    }

    [Theory]
    [InlineData("1223", "2123", 2, 2)] // Secret has repeated 2
    [InlineData("1223", "3221", 2, 2)] // All digits present but positions vary
    [InlineData("1223", "2213", 2, 2)] // Mixed
    [InlineData("1112", "2111", 2, 2)] // Multiple 1s
    [InlineData("1234", "1123", 1, 2)] // Guess has repeated digit
    public void EvaluateGuess_ComplexRepeatedDigits_ShouldCalculateCorrectly(string secret, string guess, int expectedHits, int expectedBlows)
    {
        // Act
        var (hits, blows) = GameLogic.EvaluateGuess(secret, guess);

        // Assert
        Assert.Equal(expectedHits, hits);
        Assert.Equal(expectedBlows, blows);
    }

    [Theory]
    [InlineData("123", "1234")]
    [InlineData("12345", "1234")]
    [InlineData("abcd", "1234")]
    [InlineData("1234", "abc")]
    public void EvaluateGuess_InvalidInput_ShouldThrowException(string secret, string guess)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => GameLogic.EvaluateGuess(secret, guess));
    }

    [Fact]
    public void GenerateRandomCode_ShouldGenerateValidCode()
    {
        // Act
        var code = GameLogic.GenerateRandomCode();

        // Assert
        Assert.True(GameLogic.IsValidCode(code));
        Assert.Equal(4, code.Length);
        Assert.All(code, c => Assert.True(char.IsDigit(c)));
    }

    [Fact]
    public void GenerateRandomCode_ShouldGenerateDifferentCodes()
    {
        // Act
        var codes = Enumerable.Range(0, 100).Select(_ => GameLogic.GenerateRandomCode()).ToList();

        // Assert - At least some codes should be different (very unlikely all 100 are the same)
        Assert.True(codes.Distinct().Count() > 1);
    }

    [Theory]
    [InlineData("1234", "1 2 3 4")]
    [InlineData("0000", "0 0 0 0")]
    [InlineData("9876", "9 8 7 6")]
    public void FormatCode_ValidCode_ShouldFormatWithSpaces(string code, string expected)
    {
        // Act
        var formatted = GameLogic.FormatCode(code);

        // Assert
        Assert.Equal(expected, formatted);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("")]
    public void FormatCode_InvalidCode_ShouldReturnOriginal(string code)
    {
        // Act
        var formatted = GameLogic.FormatCode(code);

        // Assert
        Assert.Equal(code, formatted);
    }

    [Theory]
    [InlineData("1223", "1232", 2, 2)]
    [InlineData("1223", "2231", 1, 3)] // Hit at pos 3, blows: 2 at pos 0, 2 at pos 1, 3 at pos 2
    [InlineData("1234", "2143", 0, 4)]
    [InlineData("5555", "5155", 3, 0)]
    [InlineData("1231", "3211", 2, 2)] // Hits at pos 0 and 3, blows at pos 1 and 2
    public void EvaluateGuess_RealWorldScenarios_ShouldCalculateCorrectly(string secret, string guess, int expectedHits, int expectedBlows)
    {
        // Act
        var (hits, blows) = GameLogic.EvaluateGuess(secret, guess);

        // Assert
        Assert.Equal(expectedHits, hits);
        Assert.Equal(expectedBlows, blows);
    }
}
