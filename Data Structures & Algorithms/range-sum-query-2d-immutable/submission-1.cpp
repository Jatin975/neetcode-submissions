class NumMatrix {
public:
    vector<vector<int>> sumMtr;

    NumMatrix(vector<vector<int>>& matrix) {
        int ROWS = matrix.size(); 
        int COLS = matrix[0].size();

        sumMtr = vector<vector<int>> (ROWS+1, vector<int> (COLS+1, 0));
        for(int i=0; i<ROWS; i++){
            int prefix = 0;
            for(int j=0; j<COLS; j++){
                prefix += matrix[i][j];
                int above =  sumMtr[i][j+1];
                sumMtr[i+1][j+1] = prefix + above;
            }
        }
    }
    
    int sumRegion(int row1, int col1, int row2, int col2) {
        int bottomRight = sumMtr[row2+1][col2+1];
        int above = sumMtr[row1][col2+1];
        int left = sumMtr[row2+1][col1];
        int topLeft = sumMtr[row1][col1];

        return bottomRight - above - left + topLeft;

        
    }
};

/**
 * Your NumMatrix object will be instantiated and called as such:
 * NumMatrix* obj = new NumMatrix(matrix);
 * int param_1 = obj->sumRegion(row1,col1,row2,col2);
 */