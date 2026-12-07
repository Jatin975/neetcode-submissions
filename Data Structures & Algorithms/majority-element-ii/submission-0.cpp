class Solution {
public:
    vector<int> majorityElement(vector<int>& nums) {
        int count1 = 0;
        int major1 = INT_MIN;
        int count2 = 0;
        int major2 = INT_MIN;

        for(int i=0; i<nums.size(); i++){
            if(nums[i] == major1){
                count1++;
            }else if(nums[i] == major2){
                count2++;
            }else if(count1 == 0){
                major1 = nums[i];
                count1 = 1;
            }else if(count2 == 0){
                major2 = nums[i];
                count2 = 1;
            }else{
                count1--;
                count2--;
            }
        }

        vector<int> res;
        int freq1 = 0;
        int freq2 = 0;
        for(int num: nums){
            if(num == major1){
                freq1++;
            }
            else if(num == major2){
                freq2++;
            }
        } 
        int majorSize = nums.size()/3;
        if(freq1 > majorSize){
            res.push_back(major1);
        }
          if(freq2 > majorSize){
            res.push_back(major2);
        }
        return res;
    }
};