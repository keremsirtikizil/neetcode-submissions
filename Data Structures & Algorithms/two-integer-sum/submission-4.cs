public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var set = new HashSet<int> ();
        int len = nums.Length;

        for(int i = 0; i < len; i ++){
            set.Add(nums[i]);
        }

        for (int i = 0; i < len; i ++){
            int diff = target-nums[i];
            if(set.Contains(diff)){
                int idx = Array.IndexOf(nums, diff);
                if (i == idx) continue;
                int[] arr = i < idx ? new int[] { i, idx } : new int[] { idx, i };
                return arr;
            }
        }
        int[] barr = {};
        return barr;
    }
}
