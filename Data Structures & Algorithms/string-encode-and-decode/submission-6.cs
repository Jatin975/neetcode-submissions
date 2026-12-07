public class Solution {

    public string Encode(IList<string> strs) {
        string res = "";
        foreach(var str in strs){
            res = res + str.Length.ToString() + "@" + str;
        }
        return res;
    }

    public List<string> Decode(string s) {
        List<string> res = new List<string>();
        int i=0;
        
        while(i<s.Length){
            int j = i;
            while(s[j] != '@'){
                j++;
            }
            int len = int.Parse(s.Substring(i, j-i));
            i = j+1;
            j = len + 1 + j;
            res.Add(s.Substring(i, len)); 
            i = j;
        }
        return res;
   }
}
