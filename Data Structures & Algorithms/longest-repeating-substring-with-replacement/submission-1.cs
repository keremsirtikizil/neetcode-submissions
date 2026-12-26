public class Solution {
    public int CharacterReplacement(string s, int k) {
        int[] frequencies = new int[30];
        int maximum = 0;
        int maxFreq = 0;
        int left = 0;
        if(s.Length == 0) return 0;
        for(int right = 0; right < s.Length; right++){
            frequencies[(s[right]-'A')]++;
            maxFreq = Math.Max(maxFreq, frequencies[(s[right]-'A')]);

            if((right-left+1) - maxFreq > k){
                frequencies[(s[left]-'A')]--;
                left++;
            }

            maximum = Math.Max(maximum, right-left+1);
        }

        return maximum;
    }

    
}
