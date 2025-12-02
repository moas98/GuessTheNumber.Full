namespace Game.Logic;

/// <summary>
/// Core game logic for calculating hits and blows in the 4-digit guessing game
/// </summary>
public static class GameLogic
{
    public const int CodeLength = 4;

    /// <summary>
    /// Validates if a code is valid (exactly 4 digits)
    /// </summary>
    public static bool IsValidCode(string code)
    {
        return !string.IsNullOrEmpty(code) 
            && code.Length == CodeLength 
            && code.All(char.IsDigit);
    }

    /// <summary>
    /// Evaluates a guess against a secret code and returns hits and blows
    /// Hit: correct digit in correct position
    /// Blow: correct digit in wrong position
    /// </summary>
    public static (int hits, int blows) EvaluateGuess(string secretCode, string guess)
    {
        if (!IsValidCode(secretCode) || !IsValidCode(guess))
        {
            throw new ArgumentException("Both secret code and guess must be exactly 4 digits");
        }

        int hits = 0;
        int blows = 0;

        // Track which positions have been matched
        bool[] secretMatched = new bool[CodeLength];
        bool[] guessMatched = new bool[CodeLength];

        // First pass: find all hits (exact position matches)
        for (int i = 0; i < CodeLength; i++)
        {
            if (secretCode[i] == guess[i])
            {
                hits++;
                secretMatched[i] = true;
                guessMatched[i] = true;
            }
        }

        // Second pass: find blows (correct digit, wrong position)
        for (int i = 0; i < CodeLength; i++)
        {
            if (guessMatched[i]) continue; // Skip if already matched as hit

            for (int j = 0; j < CodeLength; j++)
            {
                if (!secretMatched[j] && !guessMatched[i] && guess[i] == secretCode[j])
                {
                    blows++;
                    secretMatched[j] = true;
                    guessMatched[i] = true;
                    break;
                }
            }
        }

        return (hits, blows);
    }

    /// <summary>
    /// Generates a random 4-digit code
    /// </summary>
    public static string GenerateRandomCode()
    {
        var random = new Random();
        return string.Concat(Enumerable.Range(0, CodeLength).Select(_ => random.Next(0, 10)));
    }

    /// <summary>
    /// Formats a code for display (e.g., adds spacing)
    /// </summary>
    public static string FormatCode(string code)
    {
        if (!IsValidCode(code))
            return code;

        return string.Join(" ", code.ToCharArray());
    }
}
