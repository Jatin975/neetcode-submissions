class Solution {
public:

    void reversal(vector<int>& nums, int l, int r){  
        while(l<r){
            swap(nums[l], nums[r]);
            l++;
            r--;
        }
    };

    void rotate(vector<int>& nums, int k) {

        k = k % nums.size();
        int l=0, r=nums.size()- 1;
        reversal(nums, l, r);

        l = 0, r = k-1;
        reversal(nums, l, r);

        l = k, r = nums.size()-1;
        reversal(nums, l, r);
    }
};