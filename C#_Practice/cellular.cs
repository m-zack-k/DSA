// using System;
// using System.IO;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {
//         Automation();
//     }

//     static void Print(int t){
//         if (t == 0) Write("-");
//         else Write("x");
//     }

//     static string DecimalToBinary(int decimalNum){
//         /*
//         Could be like below but this is for my practice. 
//         static string DecimalToBinary(int decimalNum) =>
//         Convert.ToString(decimalNum, 2).PadLeft(8, '0');
//         */
//         string binaryNum = "";
//         while (decimalNum > 0){
//             binaryNum = (decimalNum % 2) + binaryNum;
//             decimalNum = decimalNum / 2;
//         }
//         binaryNum = binaryNum.PadLeft(8, '0');
//         return binaryNum;
//         //Can be binaryNum = Convert.ToString(decimalNum, 2); 
//     }
//     /*
//     static int BinaryToDecimal(int binaryNum){
//         int decimalNum = 0;
//         int baseNum = 1;
//         while (binaryNum > 0){
//             int reminder = binaryNum % 10;
//             decimalNum += reminder*baseNum;
//             baseNum *= 2; 
//             binaryNum /= 10;
//         }
//         return decimalNum;
//     }
//     */

//     static int[] ApplyRule(int[] state, int[] rule){
//         int[] stateAfter = new int[state.Length];
//         int left, current, right;
//         for (int i = 0; i < stateAfter.Length; ++i){
//             if (i > 0) left = state[i - 1];
//             else left = state[^1];
//             current = state[i];
//             if(i < stateAfter.Length - 1) right = state[i + 1];
//             else right = state[0]; 
//             stateAfter[i] = rule[4*left + 2*current + right];
//         }
//         return stateAfter;
//     }

//     static void PrintStateLine(int[] state){
//         for (int i=0; i<state.Length; ++i) Print(state[i]);
//     }

//     static void Automation()
//     {
//         string input = In.ReadToEnd();

//         //string[] lines = File.ReadAllLines("input.txt");

//         string[] lines = input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

//         int[] rule = new int[8];
//         char[] WolframInBinary = DecimalToBinary(int.Parse(lines[0])).ToCharArray();
        
//         for (int i = 7; i >= 0; i--){
//                 rule[i] = WolframInBinary[7 - i] - '0';
//         }
    
//         int steps = int.Parse(lines[1]);
//         string initialState = lines[2];
//         int[] state = new int[initialState.Length];
        
//         for (int i = 0; i < state.Length; ++i){
//             if (initialState[i] == '-') state[i] = 0;
//             else if(initialState[i] == 'x') state[i] = 1;
//         }
//         int j = 1;
//         while (j <= steps){
//             state = ApplyRule(state, rule);
//             if (j<=20 || j>steps - 20){
//                 PrintStateLine(state);
//                 WriteLine();
//             }
//             else if (j == 21) 
//             {
//                 WriteLine("...");
//             }
//             j++;
//         }
//     }
// }

