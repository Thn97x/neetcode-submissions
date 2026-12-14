public class Solution {
    public int MaxProfit(int[] prices) {
        int maxProfit = 0;
        int buyingPrice = prices[0];

        foreach(var price in prices){
            maxProfit = Math.Max(maxProfit, price - buyingPrice);
            buyingPrice = Math.Min(price, buyingPrice);
        } 

        return maxProfit;
        
    }
}
