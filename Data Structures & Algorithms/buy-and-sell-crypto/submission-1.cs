public class Solution {
    public int MaxProfit(int[] prices) {
        if(prices.Length < 2){
            return 0;
        }

        int profit = 0;
        int bp  = prices[0];

        for(int i=1; i<prices.Length; i++){
            int temp = prices[i] - bp;
            profit = Math.Max(profit, temp);
            if(temp <0){
                bp = prices[i];
            }
        }

        return profit;
    }
}
