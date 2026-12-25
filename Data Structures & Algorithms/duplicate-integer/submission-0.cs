public class Solution {
    public bool hasDuplicate(int[] nums) {
        if (nums.Length < 2) return false;

        long min = nums.Min();
        long max = nums.Max();
        long range = max - min + 1;

        
        bool[] seen = new bool[range];

        foreach (int x in nums) {
            int i = (int)(x - min);  
            if (seen[i]) return true;
            seen[i] = true;
        }
        return false;
    }
}

