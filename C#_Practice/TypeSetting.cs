/*
using Sytem;

class Program
{
    static void Main()
    {
        string input = Console.In.ReadToEnd();
        string output = TypeSetting(input);
        Console.Write(output);
    }

    static string TypeSetting(string s)
    {
        string OnlyAlphabets = ReplaceSpecialChars(s);
        string[] WordsInArray = OnlyAlphabets.Split(new char[] { ' '}, StringSplitOptions.RemoveEmptyEntries);
        string result = "";
        int count = 0;
        for (int i = 0; i < WordsInArray.Length; ++i){
            int WordLength = WordsInArray[i].Length;
            if (count + WordLength <= 30){
                result += WordsInArray[i] +" ";
                count += WordLength + 1;
            } else {
                result += Environment.NewLine;
                result += WordsInArray[i] + " ";
                count = WordLength + 1;
            }
        }
        return result;
    }

    static string ReplaceSpecialChars(string s)
    {
        string t = "";
        for (int i = 0; i < s.Length; ++i){
            if ((s[i] >= 'a' && s[i] <= 'z') || (s[i] >= 'A' && s[i] <= 'Z')){
                t += s[i];
            } else{
                t += " ";
            }
        }
        return t;
    }

}
*/