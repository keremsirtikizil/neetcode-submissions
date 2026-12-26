public class Solution {
    public int MaxProfit(int[] prices) {
        
        int lowest = prices[0];
        int best = 0;

        for(int j = 1; j < prices.Length; j++){
            best = Math.Max(best, prices[j]-lowest);
            lowest = Math.Min(lowest, prices[j]);
        }

        return best;

    }
}
