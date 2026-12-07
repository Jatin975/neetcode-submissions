class Solution {
public:
    vector<int> productExceptSelf(vector<int>& nums) {
        int n = nums.size();
        vector<int> prefix(n, 1);
        vector<int> suffix(n, 1);
        vector<int> output(n);

        int prod = 1;
        for(int i=1; i<n; i++){
            prod *= nums[i-1];
            prefix[i] = prod;
        }
        prod =1;
        for(int i=n-2; i>=0; i--){
            prod *= nums[i+1];
            suffix[i] = prod;
        }

        for(int i=0; i<n; i++){
            output[i] = prefix[i] * suffix[i];
        }

        return output;
    }
};
