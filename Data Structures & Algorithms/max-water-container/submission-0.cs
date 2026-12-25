public class Solution {
    public int MaxArea(int[] heights) {
        int max = 0;
        int j = 0;
        int k = heights.Length - 1;

        while(j < k){
            int current = (k - j) * Math.Min(heights[k], heights[j]);
            if(current > max) max = current;
            if(heights[k] > heights[j]) j++; else k--;
        }

        return max;
    }
}
