public class Solution {
    public string ResultingString(string s) {
        var sb = new StringBuilder(s.Length);

        foreach (char c in s) {
            if (sb.Length > 0) {
                int dif = Math.Abs(sb[sb.Length - 1] - c);
                if (dif == 1 || dif == 25) {
                    sb.Length--; // O(1) pop
                    continue;
                }
            }
            sb.Append(c); // O(1) push
        }

        return sb.ToString();
    }
}