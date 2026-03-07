namespace LeetCode.CSharp.Problems.Medium;

public class Solution1888
{
    public int MinFlips(string s)
    {
        var flipsCount = 0;
        var evenZerosOddOnesFlipsCount = 0;
        for (var i = 0; i < s.Length; i++)
        {
            if (IsFlip(i, s[i]))
            {
                evenZerosOddOnesFlipsCount++;
            }
        }
        var oddZerosEvenOnesFlipsCount = s.Length - evenZerosOddOnesFlipsCount;
        flipsCount = Math.Min(
            evenZerosOddOnesFlipsCount,
            oddZerosEvenOnesFlipsCount);
        if (s.Length % 2 == 1)
        {
            var doubleString = s + s;
            for (var windowEndIndex = s.Length; windowEndIndex < doubleString.Length; windowEndIndex++)
            {
                if (IsFlip(windowEndIndex, doubleString[windowEndIndex]))
                {
                    evenZerosOddOnesFlipsCount++;
                }
                var windowStartIndex = windowEndIndex - s.Length;
                if (IsFlip(windowStartIndex, doubleString[windowStartIndex]))
                {
                    evenZerosOddOnesFlipsCount--;
                }
                oddZerosEvenOnesFlipsCount = s.Length - evenZerosOddOnesFlipsCount;
                flipsCount = Math.Min(
                    flipsCount,
                    Math.Min(evenZerosOddOnesFlipsCount, oddZerosEvenOnesFlipsCount));
            }
        }
        return flipsCount;
    }

    private static bool IsFlip(int index, char symbol)
    {
        var isEven = index % 2 == 0;
        return (isEven && symbol == '1') || (!isEven && symbol == '0');
    }
}
