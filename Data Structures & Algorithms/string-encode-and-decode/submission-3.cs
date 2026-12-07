public class Solution {

    public string Encode(IList<string> strs) {
        string res = "";

        foreach (var s in strs){
            int len = s.Length;
            res += len.ToString() + "#";
            res += s;
        }
        Console.WriteLine(res);
        return res;
    }

    public List<string> Decode(string s) {
        int i=0;
        var res = new List<string> ();
        string stLen = "";
        while(i<s.Length){
            if(s[i] == '#'){
                int j = Int32.Parse(stLen);
                stLen = "";
                string str = "";
                i++;
                while (j>0){
                    str += s[i];
                    i++;
                    j--;
                }
                res.Add(str);   
            }else
            {
                stLen += s[i];
                i++;
            }
        }
        return res;
   }
}
