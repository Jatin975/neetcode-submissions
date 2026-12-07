public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> freq = new Dictionary<int, int>();

        for(int i=0; i<nums.Length; i++){
            if(!freq.ContainsKey(nums[i])){
                freq[nums[i]] = 1;
            }else{
                freq[nums[i]]++;
            }
        }

        List<int>[] bucketSort = new List<int>[nums.Length+1];

        for(int i=0; i<bucketSort.Length; i++){
            bucketSort[i] = new List<int>();
        }
        
        foreach(var entry in freq){
            bucketSort[entry.Value].Add(entry.Key);
        }

        int[] res = new int[k];
        int idx = 0;
        for(int i=bucketSort.Length - 1; i>0 && idx< k; i--){
            foreach(int n in bucketSort[i]){
                res[idx] = n;
                idx++;
                if(idx == k){
                    return res;
                }
            }
        }
        
        return res;
    }
}
