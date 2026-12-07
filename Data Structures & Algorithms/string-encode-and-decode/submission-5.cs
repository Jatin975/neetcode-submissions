public class Solution {

    public string Encode(IList<string> strs) {
        string res = "";
        foreach(var str in strs){
            int len = str.Length;
            res = res + len.ToString() + "#" + str;
        }

        return res;
    }

    public List<string> Decode(string s) {
        var res = new List<string> ();
        int i = 0;
        int j = 0;
        while(i< s.Length){
            j = i;
            while(s[j] != '#'){
                j++;
            }
            int len = int.Parse(s.Substring(i, j-i));
            i=j+1;
            j = i + len;
            res.Add(s.Substring(i, len));
            i=j;
        }
        return res;
   }
}
