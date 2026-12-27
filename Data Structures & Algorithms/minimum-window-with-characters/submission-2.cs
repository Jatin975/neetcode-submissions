public class Solution {
    public string MinWindow(string s, string t) {
        var countT = new Dictionary<char, int>();
        var window = new Dictionary<char, int>();

        foreach (char ch in t){
            if(countT.ContainsKey(ch)){
                countT[ch]++;
            }else{
                countT[ch] = 1;
            }
        }

        int need = countT.Count, have = 0;
        int l =0;
        int resLen = int.MaxValue;
        int[] res = [-1, -1];

        for(int r=0; r<s.Length; r++){
            char ch = s[r];
            if(window.ContainsKey(ch)){
                window[ch]++;
            }else{
                window[ch] = 1;
            }

            if(countT.ContainsKey(ch) && countT[ch] == window[ch]){
                have++;
            }

            while(have == need){
                int length = r-l+1;
                if(length < resLen){
                    resLen = length;
                    res[0] = l;
                    res[1] = r;
                }
                char leftCh = s[l];
                window[leftCh]--;

                if(countT.ContainsKey(leftCh) 
                && window[leftCh] < countT[leftCh]){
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
