// public class Solution {

//     public static void Main(){
//         Console.WriteLine(FindKthNumber(13, 2));
//     } 

//     public static int FindKthNumber(int n, int k)
//     {
//         if (k == 1) return 1;
//         IList<int> nums = new List<int>();
//         int i = 1;
//         while (i <= 9){
//             Generate(i, n, nums);
//             if (nums.Count >= k) break;
//             ++i;
//         }
//         return nums[k-1];
//     }

//     public static void Generate(int i, int limit, IList<int> nums)
//     {
//         if (i > limit) return;

//         nums.Add(i);

//         for (int j = 0; j <= 9; ++j)
//         {
//             int k = i * 10 + j;

//             if (k <= limit)
//             {
//                 Generate(k, limit, nums);
//             }
//             else
//             {
//                 break;
//             }
//         }

//     }
// }