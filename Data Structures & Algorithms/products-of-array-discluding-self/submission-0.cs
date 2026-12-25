public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int len = nums.Length;
        int totalProduct = 1;
        int[] zeros = new int[len];

        int zeros_count = 0;

        for(int i = 0; i < len; i++){

            if (nums[i] != 0 )totalProduct = totalProduct * nums[i];
            else {zeros[i] = 1; zeros_count++;}

        }

        if(zeros_count>1){
            int[] arr = new int[len];
            return arr;
        }
        else if (zeros_count == 1){
            int idx = Array.IndexOf(zeros, 1);
            int[] arr = new int[len];
            arr[idx] = totalProduct;
            return arr;
        }
        else {
            int[] arr = new int[len];
            for (int i = 0; i < len; i++){
                arr[i] = totalProduct / nums[i];
            }
            return arr;
        }
        
        

    }
}
