public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>();
        var contained =  new HashSet<int>();
        for (int i = 0; i < nums.Length; i++){
            set.Add(nums[i]);
        }

        List<int> startCandidates = new List<int> ();
        for(int i = 0; i < nums.Length; i++){
            if(!set.Contains(nums[i]-1)){
                if(!contained.Contains(nums[i])){
                    contained.Add(nums[i]);
                    startCandidates.Add(i);
                }
                else continue;
            }
        }
        int max = 0;
        for(int i = 0; i < startCandidates.Count; i++){
            int cur_max = 1;
            int curr_idx = startCandidates[i];
            int curr_val = nums[curr_idx];
            bool going = true;  

            while(going){
                int next = curr_val+1;
                if(set.Contains(next)){
                    curr_val++;
                    cur_max++;
                }else{
                    going=false;
                    if(cur_max > max) max = cur_max;
                }
            }
            


        }
        
        return max;
    }
}
