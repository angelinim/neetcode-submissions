public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>(nums);
        var ans = 0;

        foreach(var n in nums){
            if(!set.Contains(n-1)){
                var count = 0;
                var nu = n;
                while(set.Contains(nu++)){
                    count++;
                }
                ans = Math.Max(count,ans);
            }
        }

        return ans;
    }
}
