public class Solution {
    public int CharacterReplacement(string s, int k) {
        int resLen = 0;
        var window = new Dictionary<char, int>();
        int l=0;
        int maxf = 0; 
        for(int r=0; r<s.Length; r++){
            char ch = s[r];
            if(window.ContainsKey(ch)){
                window[ch]++;
            }else{
                window[ch] = 1;
            }

            maxf = Math.Max(maxf, window[ch]);

            while( (r-l+1) - maxf > k){
                char leftChar = s[l];
                window[leftChar]--;
                l++;
            }

            resLen = Math.Max(resLen, r-l+1);
        }

        return resLen;
    }
}
