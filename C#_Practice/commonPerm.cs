/*
using System;

class Program{
    static void Main(){
        string s = Console.ReadLine();
        string t = Console.ReadLine();
        Console.WriteLine(commonLetters(s, t));


    }
    static string commonLetters(string strS, string strT){
        int[] frequencyS = countAlphabets(strS);
        int[] frequencyT = countAlphabets(strT);

        string wordsInCommon = "";

        for (int i = 0; i < 26; ++i){
            int letterCount = Math.Min(frequencyS[i], frequencyT[i]);
            wordsInCommon += new string((char)('a' + i), letterCount);
        }

        return wordsInCommon;
    }

    static int[] countAlphabets(string str){
        int[] frequency = new int[26];

        foreach (char c in str){
            frequency[c - 'a'] ++;
        }

        return frequency;
    }
}
*/