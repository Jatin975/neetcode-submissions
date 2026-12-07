class Solution {
public:
    string longestCommonPrefix(vector<string>& strs) {
        string result = "";
        for(int i=0; i<strs[0].size(); i++){
            bool isPrefixChar = true;
            for(int j=1; j<strs.size(); j++){
                if(strs[j].size() < i || strs[j][i] != strs[0][i]){
                    isPrefixChar = false;
                    break;
                }
            }
            if(!isPrefixChar){
                break;
            }else{
                result += strs[0][i];
            }
        }
        return result;
    }
};