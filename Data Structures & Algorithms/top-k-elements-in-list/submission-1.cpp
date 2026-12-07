class Solution {
public:
    vector<int> topKFrequent(vector<int>& nums, int k) {
        int n = nums.size();
       vector<vector<int>> buckets(n+1);
        unordered_map<int, int> m1;
        for(int i=0; i<n; i++){
            if(m1[nums[i]]){
                m1[nums[i]]++;
            }else{
                m1[nums[i]] = 1;
            }
        }

        for(auto& [key, value] : m1){
            buckets[value].push_back(key);
        }

        vector<int> res;
        for(int i=n; i>0; i--){
            for(int j: buckets[i]){
                res.push_back(j);
                if(res.size() == k){
                    return res;
                }
            }
        }
        
        return res;
    }
};
