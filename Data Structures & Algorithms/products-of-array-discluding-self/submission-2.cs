public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int len = nums.Length;
        int[] lm = new int[len];
        int[] rm = new int[len];
        int[] res = new int[len];
        lm[0] =1;
        rm[len-1] = 1;

        for(int i=1; i<len; i++){
            lm[i] = lm[i-1] * nums[i-1];
        }

        for(int j=len-2; j>=0; j--){
            rm[j] = rm[j+1] * nums[j+1];
        }

        for(int i = 0; i<len; i++){
            res[i] = lm[i] * rm[i];
        }

        return res;
    }
}
