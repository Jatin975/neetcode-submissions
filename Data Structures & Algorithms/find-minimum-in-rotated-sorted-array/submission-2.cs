public class Solution {
    public int FindMin(int[] nums) {
        int l =0, r=nums.Length-1;
        int res = int.MaxValue;

        while(l <= r){
            if(nums[l] <= nums[r]){
                res = Math.Min(nums[l], res);
                break;
            }

            int mid = (l+r)/2;
            res = Math.Min(nums[mid], res);

            if(nums[l] <= nums[mid]){
                l = mid+1;
            }else{
                r = mid-1;
            }
        }
        return res;
    }
}
