public class Solution {
    public bool IsAnagram(string s, string t) {
        int[] scount = new int[26];
        int[] tcount = new int[26];

        if(s.Length != t.Length){
            return false;
        }
        for(int i=0; i<s.Length; i++){
            scount[s[i] - 'a']++;
            tcount[t[i] - 'a']++;
        }

        for(int i=0; i<26; i++){
            if(scount[i] != tcount[i]){
                return false;
            }
        }
        return true;
    }
}
