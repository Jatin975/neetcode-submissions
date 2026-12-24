public class Solution {
    public int FindMin(int[] nums) {

       int res = int.MaxValue;
       int l =0, r=nums.Length - 1;
        
        while(l<= r){
            if(nums[l] <= nums[r]){
                res = Math.Min(res, nums[l]);
                break;
            }
            
            int mid = (l+r)/2;
            res = Math.Min(res, nums[mid]);

            if(nums[l] <= nums[mid]){
                l = mid+1;
            }else{
                r= mid -1;
            }
        }

        return res;
    }
}
