class Solution {
public:
    void MergeArray(vector<int>& nums, int l, int r, int mid){
        vector<int> arr1;
        vector<int> arr2;

        for(int i=l; i<=mid; i++){
            arr1.push_back(nums[i]);
        }
        
        for(int i=mid+1; i<=r; i++){
            arr2.push_back(nums[i]);
        }

        int j=0;
        int k=0;
        int i=l;
        while(j<arr1.size() && k<arr2.size()){
            if(arr1[j] < arr2[k]){
                nums[i] = arr1[j];
                j++;
            }
            else{
                nums[i] = arr2[k];
                k++; 
            }
            i++;
        }

        while(j<arr1.size()){
            nums[i] = arr1[j];
            i++;
            j++;
        }
        
        while(k<arr2.size()){
            nums[i] = arr2[k];
            i++;
            k++;
        }
        return;
    }

    void MergeSortArr(vector<int>& nums, int l, int r){
        if(l>= r){
            return;
        }
        
        int mid = (l+r)/2;
        MergeSortArr(nums, l, mid);
        MergeSortArr(nums, mid+1, r);

        MergeArray(nums, l, r, mid);
    }

    vector<int> sortArray(vector<int>& nums) {
        int l=0;
        int r= nums.size()-1;

        MergeSortArr(nums, 0, nums.size()-1);

        return nums;
    }
};