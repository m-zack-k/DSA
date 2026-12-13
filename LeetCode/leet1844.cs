public class Solution {
    public string ReplaceDigits(string s) {
        var sb = new StringBuilder(s);
        for (int i = 1; i < s.Length; i += 2){
            int a = sb[i] - '0';
            sb[i] = (char)(a + sb[i-1]);
        }
        return sb.ToString();
    }
}