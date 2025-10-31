using System;
using System.ComponentModel.DataAnnotations;
using Gtk;
public class Solution1
{
    // static void Main()
    // {
    //     int[] a = [4, 3, 2, 6, 2];
    //     Console.WriteLine(PredictTheWinner(a));
    // }
    public static bool PredictTheWinner(int[] nums)
    {
        int n = nums.Length;
        int[,] dp = new int[n, n];
        int[] sum = new int[n];
        sum[0] = nums[0];
        for (int i = 1; i < n; ++i)
        {
            sum[i] = sum[i - 1] + nums[i];
        }
        for (int i = 0; i < n; ++i)
        {
            for (int j = 0; j < n - i; ++j)
            {
                int start = j;
                int end = j + i;
                if (start == end)
                {
                    dp[j, j] = nums[j];
                }
                else if (start + 1 == end)
                {
                    dp[start, end] = Math.Max(nums[start], nums[end]);
                }
                else
                {
                    int first = nums[start] + sum[end] - sum[start+1] + nums[start+1] - dp[start + 1, end];
                    int second = nums[end] + sum[end - 1] - sum[start] + nums[start] - dp[start, end - 1];
                    dp[start, end] = Math.Max(first, second);
                }
            }
        }
        return dp[0, n - 1] >= sum[n - 1] - dp[0, n - 1];


    }
}