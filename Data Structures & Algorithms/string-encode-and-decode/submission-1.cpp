class Solution {
public:

    string encode(vector<string>& strs) {
        string res="";
        for(int i=0; i<strs.size(); i++){
            res += (to_string(strs[i].size()) + "#");
            for(auto j: strs[i]){   
                res+=j;
            }
        }
        return res;
    }

    vector<string> decode(string s) {
        vector<string> res;
        string len="";
        for(int i=0; i<s.size(); i++){
            char ch = s[i];
            if(ch == '#'){
                int j = stoi(len);
                len="";
                int k = i;
                string temp = "";
                while(i<k+j){
                    i++;
                    temp += s[i];
                }
                res.push_back(temp);
            }else{
                len+=s[i];
            }
        }
        return res;
    }
};
