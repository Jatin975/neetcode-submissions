class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int profit = 0;
        int cand = prices[0];
        for(int i=1; i<prices.size(); i++){
            if(prices[i] < cand){
                cand = prices[i];
            }else{
                profit = max(profit, prices[i] - cand);
            }
        }

        return profit;
    }
};
