public class Solution {
    public string ShortestBeautifulSubstring(string s, int k) {
        int n = s.Length;
        int oneCount = 0;
        StringBuilder sb = new StringBuilder();
        string ans = "";
        int minLength = 101;
        int left = 0;
        for(int right = 0; right < n; ++right){
            sb.Append(s[right]);
            if (s[right] == '1'){
                oneCount++;
            }
            while ((oneCount > k || s[left] == '0' ) && left < right){
                if (s[left] == '1'){
                    oneCount--;
                }
                sb.Remove(0,1);
                left++;

            }
            if(oneCount == k){
                if (sb.Length < minLength){
                    ans = sb.ToString();
                    minLength = sb.Length;
                }
                if (sb.Length == minLength && string.Compare(ans, sb.ToString()) == 1){
                    ans = sb.ToString();
                    minLength = sb.Length;
                }
            }
        }
        return ans;
    }
}