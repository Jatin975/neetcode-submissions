public class Solution {
    public int[] TwoSum(int[] nums, int target) {

        Dictionary<int, int> ht = new Dictionary<int, int> ();
        int [] res = {0, 0};
        for(int i=0; i<nums.Length; i++){
            int ele = target - nums[i];
            if(ht.ContainsKey(ele)){
                res[0] = ht[ele];
                res[1] = i;
                break;
            }else{
                ht.Add(nums[i], i);
            }
        }
        return res;
    }
}
