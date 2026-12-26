public class Solution {
    public string MinWindow(string s, string t) {
        int[] freq = new int[58];
        bool [] isinT = new bool[58];
        foreach(char c in t){
            freq[(c-'A')]++;
            isinT[(c-'A')] = true;
        }
        

        int minimum = int.MaxValue;
        string minstr = "";
        int left = 0;
        int start = 0;
        for (int right = 0; right < s.Length; right++){
            if(isinT[(s[right]-'A')]) freq[s[right] - 'A']--;
            while(isDone(freq)){ // bulduk küçül
                if(minimum > (right-left+1)){
                    minimum = right-left+1;
                    start=left;
                    
                }
                if(isinT[s[left]-'A']) freq[s[left]-'A']++;
                left++;
            }
        }

        return minimum == int.MaxValue ? "" : s.Substring(start, minimum);

    }

    private bool isDone(int[] freq){ //O(1)
        foreach(int i in freq){
            if(i > 0) return false;
        }
        return true;
    }
}
