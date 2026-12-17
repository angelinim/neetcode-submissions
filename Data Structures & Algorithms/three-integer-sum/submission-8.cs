public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        // two pointer soln without dict
        var ans = new List<List<int>>();
        Array.Sort(nums);

        for(var i = 0; i < nums.Length-2; i++){
            if(i > 0 && nums[i-1] == nums[i]){
                continue;
            }
            var k = nums.Length-1;
            var j = i+1;
            while(j < k){
                var sum = nums[i]+nums[j]+nums[k];
                if(sum > 0){
                    k--;
                } else if(sum < 0){
                    j++;
                } else {
                    ans.Add(new List<int>(){nums[i],nums[j],nums[k]});
                    j++;
                    k--;
                    while(j < k && nums[j] == nums[j-1]){
                        j++;
                    }
                }
            }
        }
        return ans;
    }
}
