public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int [] lm = new int [nums.Length];
        int [] rm = new int [nums.Length];
        int [] result = new int [nums.Length];
        lm[0] = 1;
        int res = 1;
        for (int i=0; i<nums.Length-1; i++){
            res *= nums[i];
            lm[i+1] = res;
        }
         
        rm[nums.Length - 1] = 1;
        res = 1;
        for(int j= nums.Length-1; j>0; j--){
            res *= nums[j];
            rm[j-1] = res;
        }

        for(int i=0; i<nums.Length; i++){
            result[i] = lm[i] * rm[i];
        }
        return result;
    }
}
