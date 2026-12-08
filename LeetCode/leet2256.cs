public class Solution {
    public int MinimumAverageDifference(int[] nums) {
        int n = nums.Length;
        long total = 0;
        foreach (int num in nums) total += num;

        long leftSum = 0;
        long min = long.MaxValue;
        int ans = 0;

        for (int i = 0; i < n; ++i)
        {
            leftSum += nums[i];
            long leftAvg = leftSum / (i + 1);
            long rightAvg = (i == n - 1) ? 0 : (total - leftSum) / (n - 1 - i);
            long curr = Math.Abs(leftAvg - rightAvg);

            if (curr < min)
            {
                min = curr;
                ans = i;
            }
        }
        return ans;
    }
}