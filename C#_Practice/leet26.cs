// using System;
// using System.IO;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {
//         int[] nums = new int[3];
//         nums[0] = 1;
//         nums[1] = 1;
//         nums[2] = 2;
//         WriteLine(RemoveDuplicates(nums));


//     }

    
//     public static int RemoveDuplicates(int[] nums) {
//     if (nums.Length == 0) return 0;

//     int k = 1; // index of the next unique element
//     for (int i = 1; i < nums.Length; i++) {
//         if (nums[i] != nums[k - 1]) {
//             nums[k] = nums[i];
//             k++;
//         }
//     }

//     return k;
// }


// }