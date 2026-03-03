namespace LeetCode.CSharp.Problems.Medium;

public class Solution1545
{
    public char FindKthBit(int n, int k)
    {
        var array = new char[] { '0' };
        for (var i = 1; i < n && array.Length < k; i++)
        {
            var oldLength = array.Length;
            var newLength = Math.Min(oldLength * 2 + 1, k);
            var newArray = new char[newLength];
            if (oldLength < newLength)
            {
                newArray[oldLength] = '1';
            }
            for (int j = 0; j < oldLength; j++)
            {
                newArray[j] = array[j];
                var rightIndex = oldLength * 2 - j;
                if (rightIndex < newLength)
                {
                    newArray[rightIndex] = array[j] == '0' ? '1' : '0';
                }
            }
            array = newArray;
        }
        return array[k - 1];
    }
}
