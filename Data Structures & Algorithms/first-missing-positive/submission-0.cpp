class Solution {
public:
    int firstMissingPositive(vector<int>& nums) {
        int res = 1;
        int maxEle = INT_MIN;
        unordered_map<int, int> mp;

        for(int num: nums){
            mp[num]++;
            maxEle = max(maxEle, num);
        }

        while(res<= maxEle){
            if(!mp[res]){
                return res;
            }
            res++;
        }

        return res;
        
    }
};