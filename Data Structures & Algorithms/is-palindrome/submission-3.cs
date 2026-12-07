public class Solution {
    public bool IsPalindrome(string s) {

        int i=0, j = s.Length -1;

        while(i<j){
            while(i<j && !isAlphaNum(s[i])){
                i++;
            }
            while(i<j && !isAlphaNum(s[j])){
                j--;
            }

            if(char.ToLower(s[i]) != char.ToLower(s[j])){
                return false;
            }
            i++;
            j--;
        }

        return true;
    }

    public bool isAlphaNum(char ch){
        if((ch >= 'A' && ch <= 'Z') || (ch>= 'a' && ch <= 'z') || (ch>='0'&& ch<= '9')){
            return true;
        }
        return false;
    }
}
