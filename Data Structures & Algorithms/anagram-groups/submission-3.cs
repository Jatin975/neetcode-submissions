public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> hp = new Dictionary<string, List<string>>();
        var res = new List<List<string>> ();

        foreach(var str in strs){
            int j =0;
            int[] freq = new int[26];
            while(j<str.Length){
                freq[str[j] - 'a']++;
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
