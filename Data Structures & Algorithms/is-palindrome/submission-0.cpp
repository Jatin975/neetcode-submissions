class Solution {
public:
    bool isAlphanumeric(char c) {
        return (c >= '0' && c <= '9') ||
            (c >= 'A' && c <= 'Z') ||
            (c >= 'a' && c <= 'z');
    }
    bool isPalindrome(string s) {
        int p=0;
        int q=s.size()-1;
        while(p<q){
            if(!isAlphanumeric(s[p])){
                p++;
            }else if(!isAlphanumeric(s[q])){
                q--;
            }
            else if(tolower(s[p]) != tolower(s[q])){
                return false;
            }
            else{
                p++;
                q--;
            }
        }
        return true;
    }
};
