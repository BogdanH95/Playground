namespace StringProblems;

public class StringRotation
{
    /*
     * Complete the 'isNonTrivialRotation' function below.
     *
     * The function is expected to return a BOOLEAN.
     * The function accepts following parameters:
     *  1. STRING s1
     *  2. STRING s2
     */
// String rotation 
// the string is split in two, and the second part is put at the start
// it will always be two sides.
// split at 0 - len-1 -> meaning the chars at that indices will be removed

    public static bool IsNonTrivialRotation_SMART(string s1, string s2)
    {
        // if strings
        if (string.Equals(s1, s2, StringComparison.Ordinal))
            return false;

        return (s1 + s2).Contains(s2, StringComparison.Ordinal);
    }

    public static bool IsNonTrivialRotation(string s1, string s2)
    {
        if (string.Equals(s1, s2, StringComparison.Ordinal))
            return false;

        var firstLetter = s1[0];
        var index = s2.IndexOf(firstLetter);

        while (index != -1)
        {
            if (IsRotationFromIndex(s1, s2, index))
                return true;

            index = s2.IndexOf(firstLetter, index + 1);
        }

        return false;
    }

    private static bool IsRotationFromIndex(string s1, string s2, int index)
    {
        var windowLength = s1.Length - index;

        var firstS1 = new string(s1.AsSpan()[..windowLength]);
        var firstS2 = new string(s2.AsSpan()[index..]);
        var check = string.Equals(firstS1, firstS2, StringComparison.Ordinal);

        var remainderS1 = new string(s1.AsSpan()[windowLength..]);
        var remainderS2 = new string(s2.AsSpan()[..index]);
        var remainderCheck = string.Equals(remainderS1, remainderS2, StringComparison.Ordinal);

        return check && remainderCheck;
    }
}