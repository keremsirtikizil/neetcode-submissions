public class Solution {
    public bool IsPalindrome(string s) {
        string result = new string(s
        .Where(c => (c >= 'a' && c <= 'z') ||
                (c >= 'A' && c <= 'Z') ||
                (c >= '0' && c <= '9')).Select(char.ToLowerInvariant)
        .ToArray());

        char[] chars = result.ToCharArray();

        int leng = chars.Length;
        char[] reversed = new char[leng];

        for(int i = 0; i< leng; i++){
            reversed[i] = chars[leng-i-1];
        }

        for(int i =0; i < leng; i++){
            if(reversed[i] != chars[i]) return false;
        }

        return true;
    }
}
