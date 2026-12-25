public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length) return false;
        //s is the substracter, t is the adder
        int lenof= s.Length;
        char thea = 'a';
        int ascii_a = (int)thea;

        int[] counter = new int[30];

        for(int i = 0; i < 30; i ++){
            counter[i] = 0;
        }

        for(int i = 0; i < lenof; i++){
            char schar = s[i];
            char tchar = t[i];
            int ischar = (int)schar;
            int itchar = (int)tchar;
            int sindex = ischar - ascii_a;
            int tindex = itchar - ascii_a;

            counter[sindex]--;
            counter[tindex]++;
        } 
        
        for(int i = 0; i < 30; i ++){
            if(counter[i] != 0) return false;
        }

        return true;
        

    }
}
