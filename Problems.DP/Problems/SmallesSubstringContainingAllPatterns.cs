namespace Problems.DP.Problems;

public class SmallesSubstringContainingAllPatterns
{
    public static void Solve(string[] args)
    {
        int patternsCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<string> patterns = new List<string>();

        for (int i = 0; i < patternsCount; i++)
        {
            string patternsItem = Console.ReadLine();
            patterns.Add(patternsItem);
        }

        string S = Console.ReadLine();

        List<int> result = FindSmallestSubstringWindow(patterns, S);

        Console.WriteLine(String.Join("\n", result));
    }


    /*
     * Complete the 'findSmallestSubstringWindow' function below.
     *
     * The function is expected to return an INTEGER_ARRAY.
     * The function accepts following parameters:
     *  1. STRING_ARRAY patterns
     *  2. STRING S
     */
// I Check if all the patterns are there -> S + valid patterns => worng..
// TestCases: start, end, middle, single, multiple, overlapped... overlapp but behing, overlap but ahead
//
    public static List<int> FindSmallestSubstringWindow(List<string> patterns, string S)
    {
        if (patterns == null || patterns.Count == 0) return new List<int> { -1, -1 };

        // Collect all occurrences of all patterns (allowing overlap)
        var occurrences = new List<(int start, int end, string pattern)>();
        foreach (var p in patterns.Distinct())
        {
            int i = 0;
            while (i < S.Length)
            {
                int pos = S.IndexOf(p, i, StringComparison.Ordinal);
                if (pos == -1) break;
                occurrences.Add((pos, pos + p.Length - 1, p));
                i = pos + 1; // step one to allow overlaps
            }
        }

        // If any pattern missing, return [-1,-1]
        if (patterns.Any(p => !S.Contains(p))) return new List<int> { -1, -1 };

        // Sort by start index
        occurrences.Sort((a, b) => a.start.CompareTo(b.start));

        // Use sliding window over occurrences to find minimal substring covering all patterns
        var patternCount = new Dictionary<string, int>();
        int required = patterns.Distinct().Count();
        int formed = 0;
        int l = 0;
        int minLen = int.MaxValue;
        int minStart = -1, minEnd = -1;

        for (int r = 0; r < occurrences.Count; r++)
        {
            string rightPattern = occurrences[r].pattern; 
            if (!patternCount.ContainsKey(rightPattern)) patternCount[rightPattern] = 0; 
            patternCount[rightPattern]++;
            if (patternCount[rightPattern] == 1) formed++;

            // Try to shrink from the left while all patterns are present
            //Enter while only when all pattern enters. meaning when last pattern entered, try to shring the string
            while (l <= r && formed == required)
            {
                int windowStart = occurrences[l].start;
                int windowEnd = occurrences[r].end;
                int len = windowEnd - windowStart + 1;

                if (len < minLen)
                {
                    minLen = len;
                    minStart = windowStart;
                    minEnd = windowEnd;
                }

                // Shrink window
                string leftPattern = occurrences[l].pattern;
                patternCount[leftPattern]--;
                if (patternCount[leftPattern] == 0) formed--;
                // move to the next occurence why
                l++;
            }
        }

        return minStart == -1 ? new List<int> { -1, -1 } : new List<int> { minStart, minEnd };
    }


    public static List<int> findSmallestSubstringWindows(List<string> patterns, string S)
    {
        if (patterns.Count == 0) return [-1, -1];

        foreach (var pattern in patterns)
        {
            if (!S.Contains(pattern))
            {
                //Console.WriteLine($"pattern:{pattern} not found in {S} ");
                return [-1, -1];
            }
        }

        // TODO CHECK for length == 1 || Length <= patterns.Sum(x=> x.len)
        var sum = patterns.Sum(x => x.Length);
        if (S.Length <= sum)
        {
            return [0, S.Length - 1];
        }

        var leastOccuringPattern = GetLeastOccuringPatter(patterns, S);
        //Console.WriteLine($"least:{leastOccuringPattern.pattern} at: {String.Join(" | ", leastOccuringPattern.positions)}");

        var otherPatterns = patterns.Except([leastOccuringPattern.pattern]);
        //Console.WriteLine($"other: {String.Join(" | ", otherPatterns)}");
        List<List<(int start, string pattern)>> substrings = [];

        List<(int start, string pattern)> preSubstr = [];
        foreach (var start in leastOccuringPattern.positions)
        {
            preSubstr = [];
            preSubstr.Add((start, leastOccuringPattern.pattern));
            // find pattern by looping through all other patterns and finding FIRST occurence of the pattern
            foreach (var pattern in otherPatterns)
            {
                //bb

                // Find pattern going to the end
                var searchStart = start + pattern.Length > S.Length ? S.Length - 1 : start + pattern.Length;
                var left = S.LastIndexOf(pattern, searchStart, searchStart);
                //Console.WriteLine($"LastIndexOf {pattern} start:{start} pat len:{pattern.Length} remaining:{S[..(start + pattern.Length)]} len: {S.Length}");
                //Console.WriteLine($"LastIndexOf(\"zdd\"): {"zddabcxyfzddflkjabdjfzddsa;dlfxyz".LastIndexOf("zdd")}");
                // Console.WriteLine($"LastIndexOf(\"zdd\"): {S.LastIndexOf(pattern, start + pattern.Length, 0)} S:{S},S[]:{S[..(start + pattern.Length)]} start:{start}, patLen:{pattern.Length}");

                searchStart = (start - pattern.Length) < 0 ? 0 : start - pattern.Length;
                //                                8 - 2 = 6              14           6 => go for 8 char?
                //  Console.WriteLine($"{S}.IndexOf({pattern}, {start - pattern.Length}, {S.Length - searchStart}) len: {S.Length}");
                var right = S.IndexOf(pattern, searchStart, S.Length - searchStart);
                //  Console.WriteLine($"right:{right} left:{left}");
                if (right > 0 && left > 0)
                {
                    // closest to start ISSUE?!
                    var leftToStart = Math.Abs(start - left);
                    var rightToStart = Math.Abs(start - right);

                    if (leftToStart < rightToStart)
                    {
                        //  Console.WriteLine($"Added: {pattern} at left:{left}");
                        preSubstr.Add((left, pattern));
                    }
                    else
                    {
                        //    Console.WriteLine($"Added: {pattern} at right:{right}");
                        preSubstr.Add((right, pattern));
                    }
                }
                else
                {
                    //    Console.WriteLine($"Added: {pattern} at less than 0 right:{right} left:{left}");
                    preSubstr.Add((right < 0 ? left : right, pattern));
                }

                substrings.Add(preSubstr);
            }
        }

        //We have multiple list of. start position of all patterns and the pattern themselves, 
        //now we have to make a [start finish] from each of them and return the smallest.
        List<List<int>> posibilities = [];

        foreach (var sub in substrings)
        {
            // Console.WriteLine($"{substrings.Count}:{sub.Count} {String.Join(" | ", sub.Select(x=> $"{x.pattern}:{x.start}" ))}");
            // start, pattern 
            var ord = sub.OrderBy(x => x.start).ToList();
            int start = ord[0].start, end = 0;

            foreach (var pos in ord)
            {
                end = Math.Max(end, pos.start + pos.pattern.Length - 1);
            }

            posibilities.Add([start, end]);
        }

        return posibilities.OrderBy(x => x[1] - x[0]).First();
    }

    public static (string pattern, List<int> positions) GetLeastOccuringPatter(List<string> patterns, string S)
    {
        // min heap for getting the lowest observed pattern
        PriorityQueue<(string pattern, List<int> positions), int> q =
            new PriorityQueue<(string pattern, List<int> positions), int>();

        //Find the least occuring pattern
        foreach (var pattern in patterns)
        {
            var i = 0;
            var positions = new List<int>();

            while (i < S.Length)
            {
                var start = S.IndexOf(pattern, i);
                if (start == -1)
                {
                    break;
                }

                //Console.WriteLine($"Found {pattern} at {start} with i:{i}");
                i = start + 1;
                positions.Add(start);
            }

            q.Enqueue((pattern, positions), positions.Count);
        }

        return q.Dequeue();
    }

//2
//abc
//xyz
//abcxyzddflkjabdjfsa;dlfxyzabc
}