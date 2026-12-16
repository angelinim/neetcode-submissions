public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        var ans = new List<List<int>>();
        var lists = new Dictionary<string, List<int>>();
        Array.Sort(nums);
        
        for(var i = 0; i < nums.Length-2; i++){
            var st = i+1;
            var en = nums.Length-1;
            while(st < en){
                var sum = nums[i] + nums[st] + nums[en];
                if(sum > 0){
                    en--;
                } else if(sum < 0){
                    st++;
                } else {
                    lists.TryAdd(
                        $"{nums[i]},{nums[st]},{nums[en]}",
                        new List<int>([nums[i],nums[st],nums[en]])
                    );
                    st++;
                }
            }
        }

        foreach(var l in lists.Values){
            ans.Add(l);
        }

        return ans;
    }
}
