public class Solution {
    public bool IsPalindrome(string s) {
        string cleanS = "";
        foreach(char ch in s){
            if((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') || (ch>='0' && ch<= '9')){
                cleanS += ch;
            }
        }

        cleanS = cleanS.ToLower();
        int i=0, j=cleanS.Length-1;

        while(i < j){
            if(cleanS[i] != cleanS[j]){
                return false;
            }
            i++;
            j--;
        }

        return true;
    }
}
