public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        List<List<int>> res  = new List<List<int>>();

        Array.Sort(nums);

        for(int i=0; i<nums.Length-2; i++){

            if(nums[i] > 0){
                break;
            }

            if(i>0 && nums[i-1] == nums[i]){
                continue;
            }

            int l = i+1;
            int r = nums.Length - 1;

            while(l<r){
                int target = nums[i] + nums[l] + nums[r];

                if(target == 0){
                    res.Add([nums[i], nums[l], nums[r]]);
                    l++;
                    r--;

                    while(l<r && nums[l-1] == nums[l] ){
                        l++;
                    }
                    while(l<r && nums[r+1] == nums[r]){
                        r--;
                    }
                }else if(target<0){
                    l++;
                }else{
                    r--;
                }    
            }
        }

        return res;
    }
}
