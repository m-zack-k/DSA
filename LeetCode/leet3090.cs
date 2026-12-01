public class Solution {
    public int MaximumLengthSubstring(string s) {
        int n = s.Length;
        int[] count  = new int[26];
        count[s[0] - 'a']++;
        int ans = 2;
        for(int left=0, right = 1; right < n; ++right){
            int curr = s[right] - 'a';
            count[curr]++;
            while (count[curr] > 2){
                count[s[left] - 'a']--;
                left++;
            }
            ans = Math.Max(ans, right - left + 1);
        }

        return ans;
    }
}