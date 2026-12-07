public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> hp = new Dictionary<int,int>();
        int [] res = new int[2];
        for(int i=0; i<nums.Length; i++){
            int diff = target - nums[i];
            if(hp.ContainsKey(diff)){
                res[0] = hp[diff];
                res[1] = i;
                return res;
            }
            hp[nums[i]] = i;
        }
        return res;
    }
}
