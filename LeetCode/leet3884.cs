public class Solution {
    public int FirstMatchingIndex(string s) {
        int n = s.Length;
        for (int i = 0; i < n /2; ++i){
            if (s[i] == s[n - i - 1]){
                return i;
            }
        }
        if (n % 2 == 1){
            return n / 2;
        }
        return -1;
    }
}