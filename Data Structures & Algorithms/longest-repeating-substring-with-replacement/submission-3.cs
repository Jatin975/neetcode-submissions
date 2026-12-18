public class Solution {
    public int CharacterReplacement(string s, int k) {
        int res = 0;
        int[] count = new int[26];
        int l = 0;
        int maxf = 0;

        for(int r= 0; r<s.Length; r++){
            if(count[s[r] - 'A'] == 0){
                count[s[r]- 'A'] = 1;
            }else{
                count[s[r]- 'A']++;
            }
            maxf = Math.Max(maxf, count[s[r]- 'A']);

            while((r-l+1) - maxf > k){
                count[s[l] -'A']--;
                l++;
            }
            res = Math.Max(res, r-l+1);
        }

        return res;
    }
}
