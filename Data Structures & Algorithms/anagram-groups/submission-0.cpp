class Solution {
public:
    vector<vector<string>> groupAnagrams(vector<string>& strs) {
        map<vector<int>, vector<string>> m1;
        vector<vector<string>> res;
        
        for(const string& str : strs){
            vector<int> count (26, 0);
            for(char ch : str){
                count[ch-'a']++; 
            }
            m1[count].push_back(str);
        }

        for(auto& [key,group] : m1){
            res.push_back(group);
        }
        return res;
    }
};
