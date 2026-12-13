namespace Scripts;

/// <summary>
/// Provides mathematical operations for integer values.
/// </summary>
public static class MathHelper
{
    /// <summary>
    ///Adds two integers.
    /// </summary>
    /// <param name="a">The first integer to add.</param>
    /// <param name="b">The second integer to add.</param>
    /// <returns>The sum of <paramref name="a"/> and <paramref name="b"/>.</returns>
    public static int Add(int a, int b) => a + b;

    /// <summary>
    ///Subtracts the second integer from the first.
    /// </summary>
    /// <param name="a">The integer to subtract from.</param>
    /// <param name="b">The integer to subtract.</param>
    /// <returns>The difference between <paramref name="a"/> and <paramref name="b"/>.</returns>
    public static int Subtract(int a, int b) => a - b;
}