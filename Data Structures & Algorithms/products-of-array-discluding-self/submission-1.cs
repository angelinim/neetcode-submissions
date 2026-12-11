public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var prod = 1;
        var zeroCount = 0;
        for(var i = 0; i < nums.Length; i++){
            if(nums[i] == 0) {
                zeroCount++;
            } else {
                prod = nums[i] * prod;
            }
        }
        var ans = new int[nums.Length];
        if(zeroCount > 1){
            return ans;
        } else if (zeroCount == 1){
            for(var i = 0; i < nums.Length; i++){
                if(nums[i] == 0){
                    ans[i] = prod;
                    return ans;
                }
            }
        }
        for(var j = 0; j < nums.Length; j++){
            ans[j] = prod/nums[j];
        }
        return ans;
    }
}
