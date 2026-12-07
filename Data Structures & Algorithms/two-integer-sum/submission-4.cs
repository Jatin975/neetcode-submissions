public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> diff = new Dictionary<int, int>();
        int [] result = new int[2];

        for(int i=0; i<nums.Length; i++){
            int y = target - nums[i];
            if(diff.ContainsKey(y)){
                result[0] = diff[y];
                result[1] = i;
                return result;
            }
            diff[nums[i]] = i;
        }
        return result;
    }
}
