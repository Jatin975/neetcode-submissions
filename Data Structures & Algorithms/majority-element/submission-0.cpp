class Solution {
public:
    int majorityElement(vector<int>& nums) {
        unordered_map<int, int> m1;

        for(int i=0; i<nums.size(); i++){
            if(m1[nums[i]]){
                m1[nums[i]] += 1;
            }
            else{
                m1[nums[i]] = 1;
            }
        }

       int res =0;
           for (auto i : m1){
            if(i.second > (nums.size()/2)){
                res = i.first;
                return res;
            }
           }
    return res;
    }
};