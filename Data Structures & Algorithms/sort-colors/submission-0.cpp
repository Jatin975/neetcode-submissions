class Solution {
public:
    void sortColors(vector<int>& nums) {
        // int n = max(nums.size(), 2);
        int n = nums.size();
        int count[3] = {0};
        vector<int> res (n, 0);

        for(int i=0; i<n; i++){
            count[nums[i]]++;
        }

        for(int i=1; i<3; i++){
            count[i] += count[i-1];
        }

        for(int i=n-1; i>=0; i--){
            res[--count[nums[i]]] = nums[i];
        }

        for(int i=0; i<n; i++){
            nums[i] = res[i];
        }
    }
};