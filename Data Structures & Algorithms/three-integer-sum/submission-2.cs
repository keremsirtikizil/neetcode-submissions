public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        List<List<int>> triplets = new List<List<int>>();
        var covered_set = new HashSet<int>();
        Array.Sort(nums);
        for(int i = 0; i < nums.Length; i++){
            int target = (-1) * nums[i];
            if(covered_set.Contains(target)) continue;
            covered_set.Add(target);
            int j = i + 1;
            int k = nums.Length -1;
            if(k == j) break;

            while(j < k){
                if(target == nums[k] + nums[j]){
                    List<int> newlist = new List<int> {nums[i], nums[j], nums[k]};
                    triplets.Add(newlist);
                    k--;j++;
                    while(nums[j] == nums[j-1] && j < k) j++;
                }else if(target < nums[k] + nums[j]){
                    k--;
                }else j++;
            }



        }
        return triplets;

    }
}
