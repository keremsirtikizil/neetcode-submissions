public class Solution {
    public int Search(int[] nums, int target) {
        return find(nums, target, 0, nums.Length - 1);
    }

    private int find(int[] nums, int target, int l, int r){

        if(l == r){
            if(nums[r] == target) return r;
            else return -1;
        }

        int mid = l + (r - l) / 2;

        if(nums[l] > nums[mid]){                                  // distortion on the left, so mid..r is sorted
            if(target > nums[mid] && target <= nums[r])
                return find(nums, target, mid + 1, r);
            else
                return find(nums, target, l, mid);
        }
        else{                                                     // no distortion on the left, so l..mid is sorted
            if(target >= nums[l] && target <= nums[mid])
                return find(nums, target, l, mid);
            else
                return find(nums, target, mid + 1, r);
        }
    }
}