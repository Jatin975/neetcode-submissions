class Solution {
public:
    bool hasDuplicate(vector<int>& nums) {
        map<int, bool> m1;

        for(int num : nums){
            if(m1[num] == true){
                return true;
            }
            m1[num] = true;
        }
        return false;
    }
};