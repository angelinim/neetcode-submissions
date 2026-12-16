public class Solution {
    public int MaxArea(int[] heights) {
        var ans = 0;
        var s = 0;
        var e = heights.Length-1;

        while(s < e){
            var minHeight = Math.Min(heights[s], heights[e]);
            var dist = e-s;
            ans = Math.Max(ans, minHeight*dist);
            if(heights[s] <= heights[e]){
                s++;
            } else {
                e--;
            }
        }
        return ans;
    }
}
