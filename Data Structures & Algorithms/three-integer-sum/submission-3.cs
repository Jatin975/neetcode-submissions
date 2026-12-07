public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Dictionary<string, List<int>> hp = new Dictionary<string, List<int>>();
        var res = new List<List<int>>();

        Array.Sort(nums);

        for(int i=0; i<nums.Length-2; i++){
            int j = i+1;
            int k = nums.Length-1;
            while(j<k){
                if(nums[j] + nums[k] == (-1 * nums[i])){
                    List<int> treplet = [nums[i], nums[j], nums[k]];
                    string temp = string.Join(",", treplet);
                    if(!hp.ContainsKey(temp)){
                        hp[temp] = treplet;
                    }
                    j++;
                    k--;
                }else if(nums[j] + nums[k] > (-1 * nums[i])){
                    k--;
                }else{
                    j++;
                }
            }
        }

        foreach(var entry in hp ){
            res.Add(entry.Value);
        }

        return res;
    }
}
