public class Solution {
    public int MaxProfit(int[] prices) {
        var maxProfit = 0;
        var buyIndex = 0;

        for(int i = 0; i < prices.Length; i++){
            if(prices[i] <= prices[buyIndex]){
                buyIndex = i;
            } else {
                var newProfit = prices[i]-prices[buyIndex];
                maxProfit = Math.Max(maxProfit,newProfit);
            }
        }

        return maxProfit;
    }
}
