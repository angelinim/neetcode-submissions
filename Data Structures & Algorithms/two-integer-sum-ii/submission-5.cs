public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        // hashmap soln
        var ans = new int[2];
        var dict = new Dictionary<int,int>();

        for(var i = 0; i < numbers.Length; i++){
            var dif = target-numbers[i];
            if(dict.TryGetValue(dif, out var val)){
                ans[0] = val+1;
                ans[1] = i+1;
                break;
            }
            dict[numbers[i]] = i;
        }

        return ans;
    }
}
