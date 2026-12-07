public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
       List<int>[] freq = new List<int> [nums.Length + 1];
        Dictionary<int, int> count = new Dictionary<int, int> ();

        for(int i=0; i<=nums.Length; i++){
            freq[i] = new List<int>();
        }

        foreach(var num in nums){
            if(!count.ContainsKey(num)){
                count[num] = 1;
            }else{
                count[num]++;
            }
        }
        foreach(var entry in count){
            freq[entry.Value].Add(entry.Key);
        }
        int[] res = new int[k];
        int idx = 0;

        for(int i = freq.Length -1; i>0 && idx <k; i--){
            foreach(int n in freq[i]){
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
