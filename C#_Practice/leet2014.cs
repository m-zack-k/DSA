using System;
using System.Collections.Generic;
using Pango;

public class Solution2014
{
    public string LongestSubsequenceRepeatedK(string s, int k)
    {
        int[] charCount = new int[26];
        List<int> chars = new List<int>();
        string res = "";
        Queue<string> q = new Queue<string>();
        q.Enqueue("");


        foreach (char c in s) charCount[c - 'a']++;

        for (char c = 'a'; c <= 'z'; ++c)
        {
            if (charCount[c - 'a'] >= k) chars.Add(c);
        }

        while (q.Count > 0)
        {
            string current = q.Dequeue();
            if (current.Length * k > s.Length) return res;
            foreach (char c in chars)
            {
                string newStr = current + c;
                if (IsSubSeq(newStr, s, k))
                {
                    q.Enqueue(newStr);
                    res = newStr;
                }
            }
        }

        return res;
    }

    public bool IsSubSeq(string sub, string s, int k)
    {
        int i = 0;
        foreach (char c in s)
        {
            if (c == sub[i])
            {
                i++;
                if (i == sub.Length)
                {
                    k--;
                    if (k == 0) return true;
                    i = 0;
                }
            }
        }
        return false;
    }
}