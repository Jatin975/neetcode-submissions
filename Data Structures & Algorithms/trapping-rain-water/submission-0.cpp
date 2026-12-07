class Solution {
public:
    int trap(vector<int>& height) {
        int lmax = 0;
        int rmax = 0;
        int res = 0;
        int l = 0;
        int r = height.size()-1;
        while(l<r){
           if(height[l] <= height[r]){
            if(height[l] < lmax){
                res += lmax - height[l];
            }
            else{
                lmax = height[l];
            }
            l++;
           }
           else{
            if(height[r] < rmax){
                res += rmax - height[r];
            }
            else{
                rmax = height[r];
            }
            r--;
           } 
        }
        return res;
    }
};
