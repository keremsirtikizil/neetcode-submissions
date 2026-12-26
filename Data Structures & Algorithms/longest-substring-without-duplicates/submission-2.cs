public class Solution {
    
    
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> window = new HashSet<char>();    
        int l = 0;                                     
        int best = 0;

        for (int r = 0; r < s.Length; r++)             
        {
            while (window.Contains(s[r]))             
            {
                window.Remove(s[l]);                   
                l++;
            }

            window.Add(s[r]);                         
            best = Math.Max(best, r - l + 1);
        }

        return best;
    }

}
