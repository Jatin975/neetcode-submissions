public class Solution {
    public bool IsValidSudoku(char[][] board) {
        Dictionary<int, HashSet<char>> hr = new Dictionary<int, HashSet<char>> ();
        Dictionary<int, HashSet<char>> hc = new Dictionary<int, HashSet<char>> ();
        Dictionary<string, HashSet<char>> hg = new Dictionary<string, HashSet<char>> ();

        for(int i=0; i<9; i++){
            for(int j=0; j<9; j++){
                if (board[i][j] == '.'){
                    continue;
                }
                string squareKey = (i/3) + "," + (j/3);
                if(hr.ContainsKey(i) && hr[i].Contains(board[i][j]) || 
                hc.ContainsKey(j) && hc[j].Contains(board[i][j]) || 
                hg.ContainsKey(squareKey) && hg[squareKey].Contains(board[i][j])
                ){
                    return false;
                }

                if(!hr.ContainsKey(i)){
                    hr[i] = new HashSet<char>();
                }if(!hc.ContainsKey(j)){
                    hc[j] = new HashSet<char>();
                }
                if(!hg.ContainsKey(squareKey)){
                    hg[squareKey] = new HashSet<char>();
                }

                hr[i].Add(board[i][j]);
                hc[j].Add(board[i][j]);
                hg[squareKey].Add(board[i][j]);
            }
        }

        return true;
    }
}
