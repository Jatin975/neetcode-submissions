public class Solution {
    public int CharacterReplacement(string s, int k) {
        Dictionary<char, int> hs = new Dictionary<char, int> ();
        int l=0;
        int maxf = 0;
        int res = 0;
        for(int r=0; r<s.Length; r++){

            if(hs.ContainsKey(s[r])){
                hs[s[r]]++;
            }else{
                hs[s[r]] = 1;
            }

            maxf = Math.Max(maxf, hs[s[r]]);

            while((r-l+1) - maxf > k){
                hs[s[l]]--;
                l++;
            }

            res = Math.Max(res, r-l+1);
        }

        return res;
    }
}
