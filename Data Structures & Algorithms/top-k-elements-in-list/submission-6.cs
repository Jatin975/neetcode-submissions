public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> freq = new Dictionary<int, int>();

        foreach(var num in nums){
            if(freq.ContainsKey(num)){
                freq[num]++;
            }else{
                freq[num] = 1;
            }
        }

        List<int>[] buckets = new List<int>[nums.Length+1];

        for(int i=0; i<buckets.Length; i++){
            buckets[i] = new List<int> ();
        }

        foreach (var entry in freq){
            buckets[entry.Value].Add(entry.Key);
        }

        int idx = 0;
        int[] res = new int[k];
        for(int i=buckets.Length-1; i>0 && idx < k; i--){
            int j=0;
            while(j<buckets[i].Count && idx < k){
                res[idx] = buckets[i][j];
                idx++;
                j++;
            }
        }
        return res;
    }
}
