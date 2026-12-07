class Solution {
public:
    int removeElement(vector<int>& nums, int val) {
        int p=0, r=0, res=0;

        while(r<nums.size()){
            if(nums[r] != val){
                res++;
                swap(nums[p], nums[r]);
                p++;
                r++;
            }
            else{
                r++;
            }
        }
        return res;
    }
};