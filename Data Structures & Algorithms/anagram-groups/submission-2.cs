public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        List<List<string>> res = new List<List<string>> ();

        Dictionary<string, List<string>> hp = new Dictionary<string, List<string>>();

        for(int i=0; i<strs.Length; i++){
            string str = strs[i];
            int j = 0;
            int[] freq = new int[26];

            while(j<str.Length){
                freq[str[j] - 'a' ]++;
                j++;
            }
            
            string hpKey = string.Join(",", freq);

            if(!hp.ContainsKey(hpKey)){
                hp[hpKey] = new List<string>();
            }
            hp[hpKey].Add(str);
        }

        foreach(var entry in hp){
           res.Add(entry.Value);
        }
        return res;
    }
}
