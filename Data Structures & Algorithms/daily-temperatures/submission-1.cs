public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        Stack<int[]> temp = new Stack<int[]>();
        int[] res = new int[temperatures.Length];

        for(int i=0; i<temperatures.Length; i++){
            int t = temperatures[i];

            while(temp.Count > 0 && t > temp.Peek()[0]){
                int[] pair = temp.Pop();
                res[pair[1]] = i - pair[1];
            }

            temp.Push(new int[] {t, i});
        }

        return res;
    }
}
