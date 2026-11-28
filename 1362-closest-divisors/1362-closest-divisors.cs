public class Solution {
    public int[] ClosestDivisors(int num) {
        var maxDivisorsPlusOne = GetPairDivisorsWithMinDifference(num + 1);
        var maxDivisorsPlusTwo = GetPairDivisorsWithMinDifference(num + 2);

        var differencePlusOne = Math.Abs(maxDivisorsPlusOne[0] - maxDivisorsPlusOne[1]);
        var differencePlusTwo = Math.Abs(maxDivisorsPlusTwo[0] - maxDivisorsPlusTwo[1]);

        if (differencePlusOne < differencePlusTwo)
            return maxDivisorsPlusOne;
        else
            return maxDivisorsPlusTwo;
    }

    private int[] GetPairDivisorsWithMinDifference(int num)
    {
        var result = new int[2] { num, 1 };

        for (int i = (int)Math.Sqrt(num); i >= 1; i--)
        {
            if (num % i == 0 && (Math.Abs((num / i) - i) < Math.Abs(result[0] - result[1])))
            {
                result[0] = num / i;
                result[1] = i;
            }
        }

        return result;
    }
}