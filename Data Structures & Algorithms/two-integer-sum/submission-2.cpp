class Solution {
public:
    vector<int> twoSum(vector<int>& nums, int target) {
        unordered_map<int, int> m1; 
        vector<int> result(2,0);
        int firstIdx =0;
        int secondIdx =0;
        for(int i=0; i<nums.size(); i++){
            int diff = target - nums[i];
            if(m1.count(diff)){
                result[0] = m1[diff];
                result[1] = i;
                break;
            }

            m1[nums[i]] = i;
        }

        return result;
    }
};
