public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var map = new Dictionary<int,int>();

        for(var i = 0; i < nums.Length; i++){
            if(map.TryGetValue(target - nums[i], out var n)){
                return [n,i];
            } else {
                map[nums[i]] = i;
            }
        }

        return [-1,-1];
    }
}
