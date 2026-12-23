public class Solution {
    public string MinWindow(string s, string t) {
        var countT = new Dictionary<char, int>();
        var window = new Dictionary<char, int>();

        foreach(char ch in t){
            if(countT.ContainsKey(ch)){
                countT[ch]++;
            }else{
                countT[ch] = 1;
            }
        }

        int l = 0, resLen = int.MaxValue;
        int[] res = {-1, -1};
        int need = countT.Count, have = 0;

        for(int r=0; r<s.Length; r++){
            char ch = s[r];
            if(window.ContainsKey(ch)){
                window[ch]++;
            }else{
                window[ch] = 1;
            }

            if(countT.ContainsKey(ch) && window[ch] == countT[ch]){
                have++;
            }

            while(have == need){

                if(r-l+1 < resLen){
                    resLen = r-l+1;
                    res[0] = l;
                    res[1] = r;
                }
                char leftChar = s[l];
                window[leftChar]--;

                if(countT.ContainsKey(leftChar) 
                && window[leftChar]< countT[leftChar]){
                    have--;
                }
                l++;
            }
        }

        if(resLen == int.MaxValue){
            return "";
        }

        return s.Substring(res[0], resLen);
        
    }
}
