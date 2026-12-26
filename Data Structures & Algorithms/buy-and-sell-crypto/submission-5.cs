public class Solution{   
    public int MaxProfit(int[] prices)
    {
        return Solve(1, prices[0], prices);
    }

    // best profit if I sell on day j or later, given the cheapest price before j
    private int Solve(int j, int lowest, int[] prices)
    {
        if (j >= prices.Length) return 0;                                    // no days left

        int sellToday = prices[j] - lowest;
        int sellLater = Solve(j + 1, Math.Min(lowest, prices[j]), prices);

        return Math.Max(sellToday, sellLater);
    }
}