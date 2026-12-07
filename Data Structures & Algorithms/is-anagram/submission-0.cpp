class Solution {
public:
    bool isAnagram(string s, string t) {
        map<char, int> m1;

        if(s.size() != t.size()){
            return false;
        }

        for(char character: s){
            if(m1[character]){
                m1[character]+=1;
            }
            else{
                m1[character] = 1;
            }
        }

        for(char character: t){
            if(m1[character]){
                m1[character]-=1;
            }
            else{
                return false;
            }
        }

        for(int i=0; i<m1.size() ; i++){
            if(m1[i] != 0){
                return false;
            }
        }
        return true;
    }
};
